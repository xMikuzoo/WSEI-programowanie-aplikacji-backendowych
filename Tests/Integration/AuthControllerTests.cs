using System.Net;
using System.Net.Http.Json;
using AppCore.DTOs.Auth;

namespace Tests.Integration;

public class AuthControllerTests : IClassFixture<ParkingAppTestFactory>
{
    private readonly ParkingAppTestFactory _factory;

    public AuthControllerTests(ParkingAppTestFactory factory) => _factory = factory;

    [Fact]
    public async Task Login_ValidAdmin_ReturnsTokenWithAdministratorRole()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginDto
        {
            Email = "admin@app.pl",
            Password = "Admin@123!"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(auth);
        Assert.False(string.IsNullOrWhiteSpace(auth!.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(auth.RefreshToken));
        Assert.Contains("Administrator", auth.User.Roles);
    }

    [Fact]
    public async Task Login_InvalidPassword_ReturnsUnauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginDto
        {
            Email = "admin@app.pl",
            Password = "WrongPassword!"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_ValidManager_ReturnsTokenWithManagerRole()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginDto
        {
            Email = "manager@app.pl",
            Password = "Manager@123!"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(auth);
        Assert.Contains("Manager", auth!.User.Roles);
    }

    [Fact]
    public async Task Refresh_ValidRefreshToken_ReturnsNewTokens()
    {
        using var client = _factory.CreateClient();
        var login = await client.PostAsJsonAsync("/api/auth/login", new LoginDto
        {
            Email = "operator@app.pl",
            Password = "Operator@123!"
        });
        var initial = await login.Content.ReadFromJsonAsync<AuthResponseDto>();

        var refresh = await client.PostAsJsonAsync("/api/auth/refresh", new RefreshTokenDto(
            initial!.AccessToken, initial.RefreshToken));

        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);
        var refreshed = await refresh.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotEqual(initial.RefreshToken, refreshed!.RefreshToken);
    }
}
