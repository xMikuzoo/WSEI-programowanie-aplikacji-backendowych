using System.Data.Common;
using AppCore.DTOs.Auth;
using AppCore.Exceptions;
using AppCore.Identity;
using Infrastructure.EntityFramework.Context;
using Infrastructure.EntityFramework.Entities;
using Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;

namespace Tests;

public class AuthServiceTests : IDisposable
{
    private readonly DbConnection _connection;
    private readonly ParkingDbContext _context;
    private readonly JwtSettings _jwtSettings;
    private readonly Mock<UserManager<AppUser>> _userManagerMock;
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ParkingDbContext>()
            .UseSqlite(_connection)
            .Options;
        _context = new ParkingDbContext(options);
        _context.Database.EnsureCreated();

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Issuer"] = "TestIssuer",
                ["Jwt:Audience"] = "TestAudience",
                ["Jwt:SecretKey"] = "super-long-secret-key-for-testing-purposes-only-1234567890",
                ["Jwt:ExpiryInMinutes"] = "60",
                ["Jwt:RefreshTokenDays"] = "7"
            })
            .Build();
        _jwtSettings = new JwtSettings(configuration);

        _userManagerMock = CreateUserManagerMock();
        _service = new AuthService(_userManagerMock.Object, _context, _jwtSettings);
    }

    [Fact]
    public async Task LoginAsync_WhenUserNotFound_ThrowsAuthenticationFailed()
    {
        _userManagerMock.Setup(m => m.FindByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((AppUser?)null);

        var dto = new LoginDto { Email = "nope@app.pl", Password = "x" };

        await Assert.ThrowsAsync<AuthenticationFailedException>(() => _service.LoginAsync(dto));
    }

    [Fact]
    public async Task LoginAsync_WhenPasswordWrong_ThrowsAuthenticationFailed()
    {
        var user = MakeUser("user@app.pl", SystemUserStatus.Active);
        _userManagerMock.Setup(m => m.FindByEmailAsync(user.Email!)).ReturnsAsync(user);
        _userManagerMock.Setup(m => m.CheckPasswordAsync(user, It.IsAny<string>())).ReturnsAsync(false);
        _userManagerMock.Setup(m => m.AccessFailedAsync(user)).ReturnsAsync(IdentityResult.Success);

        var dto = new LoginDto { Email = user.Email!, Password = "Wrong!" };

        await Assert.ThrowsAsync<AuthenticationFailedException>(() => _service.LoginAsync(dto));
        _userManagerMock.Verify(m => m.AccessFailedAsync(user), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WhenInactiveAccount_ThrowsAuthenticationFailed()
    {
        var user = MakeUser("inactive@app.pl", SystemUserStatus.Inactive);
        _userManagerMock.Setup(m => m.FindByEmailAsync(user.Email!)).ReturnsAsync(user);
        _userManagerMock.Setup(m => m.CheckPasswordAsync(user, It.IsAny<string>())).ReturnsAsync(true);

        var dto = new LoginDto { Email = user.Email!, Password = "Pass@123" };

        var ex = await Assert.ThrowsAsync<AuthenticationFailedException>(() => _service.LoginAsync(dto));
        Assert.Contains("nieaktywne", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task LoginAsync_WhenValid_ReturnsAccessAndRefreshTokens()
    {
        var user = MakeUser("valid@app.pl", SystemUserStatus.Active);
        _userManagerMock.Setup(m => m.FindByEmailAsync(user.Email!)).ReturnsAsync(user);
        _userManagerMock.Setup(m => m.CheckPasswordAsync(user, It.IsAny<string>())).ReturnsAsync(true);
        _userManagerMock.Setup(m => m.IsLockedOutAsync(user)).ReturnsAsync(false);
        _userManagerMock.Setup(m => m.ResetAccessFailedCountAsync(user)).ReturnsAsync(IdentityResult.Success);
        _userManagerMock.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);
        _userManagerMock.Setup(m => m.GetRolesAsync(user)).ReturnsAsync(new List<string> { UserRole.Administrator.ToString() });

        var response = await _service.LoginAsync(new LoginDto { Email = user.Email!, Password = "Pass@123" });

        Assert.False(string.IsNullOrWhiteSpace(response.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(response.RefreshToken));
        Assert.True(response.ExpiresAt > DateTime.UtcNow);
        Assert.Contains(UserRole.Administrator.ToString(), response.User.Roles);

        // Refresh token persisted
        var stored = await _context.RefreshTokens.SingleAsync(t => t.UserId == user.Id);
        Assert.True(stored.IsActive);
        Assert.Equal(response.RefreshToken, stored.Token);
    }

    [Fact]
    public async Task RevokeTokenAsync_WhenActiveToken_RevokesIt()
    {
        var refresh = new RefreshToken
        {
            UserId = "user-id",
            Token = "active-token-value",
            ExpiresAt = DateTime.UtcNow.AddDays(1)
        };
        _context.RefreshTokens.Add(refresh);
        await _context.SaveChangesAsync();

        await _service.RevokeTokenAsync(refresh.Token);

        var stored = await _context.RefreshTokens.SingleAsync(t => t.Token == refresh.Token);
        Assert.False(stored.IsActive);
        Assert.True(stored.IsRevoked);
    }

    [Fact]
    public async Task RevokeTokenAsync_WhenTokenMissing_ThrowsAuthenticationFailed()
    {
        await Assert.ThrowsAsync<AuthenticationFailedException>(() =>
            _service.RevokeTokenAsync("does-not-exist"));
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    private static AppUser MakeUser(string email, SystemUserStatus status) => new()
    {
        Id = Guid.NewGuid().ToString(),
        UserName = email,
        NormalizedUserName = email.ToUpper(),
        Email = email,
        NormalizedEmail = email.ToUpper(),
        EmailConfirmed = true,
        FirstName = "Test",
        LastName = "User",
        FullName = "Test User",
        Department = "QA",
        Status = status
    };

    private static Mock<UserManager<AppUser>> CreateUserManagerMock()
    {
        var store = new Mock<IUserStore<AppUser>>();
        return new Mock<UserManager<AppUser>>(
            store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
    }
}
