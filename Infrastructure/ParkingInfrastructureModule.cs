using AppCore.Authorization;
using AppCore.Identity;
using AppCore.Repositories;
using AppCore.Services;
using AppCore.Services.Export;
using Infrastructure.EntityFramework.Context;
using Infrastructure.EntityFramework.Entities;
using Infrastructure.EntityFramework.Repositories;
using Infrastructure.EntityFramework.UnitOfWork;
using Infrastructure.Memory;
using Infrastructure.Reports;
using Infrastructure.Security;
using Infrastructure.Seeders;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure;

public static class ParkingInfrastructureModule
{
    public static IServiceCollection AddParkingEfModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ParkingDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("ParkingDb")
                              ?? "Data Source=parking.db"));

        services.AddScoped<IVehicleRepository, EfVehicleRepository>();
        services.AddScoped<IParkingGateRepository, EfParkingGateRepository>();
        services.AddScoped<IParkingSessionRepository, EfParkingSessionRepository>();
        services.AddScoped<IParkingTariffRepository, EfParkingTariffRepository>();
        services.AddScoped<ICameraCaptureRepository, EfCameraCaptureRepository>();
        services.AddScoped<IParkingUnitOfWork, EfParkingUnitOfWork>();
        services.AddScoped<IParkingGateService, ParkingGateService>();

        services.AddIdentity<AppUser, AppRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = false;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddEntityFrameworkStores<ParkingDbContext>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IReportExporter, CsvReportExporter>();
        services.AddScoped<IReportExporter, PdfReportExporter>();
        services.AddScoped<IDataSeeder, IdentityDbSeeder>();
        services.AddScoped<IDataSeeder, ParkingDataSeeder>();

        return services;
    }

    public static IServiceCollection AddParkingMemoryModule(this IServiceCollection services)
    {
        services.AddSingleton<IVehicleRepository, InMemoryVehicleRepository>();
        services.AddSingleton<IParkingGateRepository, InMemoryParkingGateRepository>();
        services.AddSingleton<IParkingSessionRepository, InMemoryParkingSessionRepository>();
        services.AddSingleton<IParkingTariffRepository, InMemoryParkingTariffRepository>();
        services.AddSingleton<ICameraCaptureRepository, InMemoryCameraCaptureRepository>();
        services.AddSingleton<IParkingUnitOfWork, MemoryParkingUnitOfWork>();
        services.AddSingleton<IParkingGateService, ParkingGateService>();

        return services;
    }

    public static IServiceCollection AddJwt(this IServiceCollection services, JwtSettings jwtSettings)
    {
        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = jwtSettings.GetSymmetricKey(),
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy(AppPolicies.AdminOnly.Name(),
                policy => policy.RequireRole(UserRole.Administrator.ToString()));

            options.AddPolicy(AppPolicies.ParkingOperator.Name(),
                policy => policy.RequireRole(
                    UserRole.Administrator.ToString(),
                    UserRole.ParkingOperator.ToString()));

            options.AddPolicy(AppPolicies.RegisteredUser.Name(),
                policy => policy.RequireRole(
                    UserRole.Administrator.ToString(),
                    UserRole.ParkingOperator.ToString(),
                    UserRole.RegisteredUser.ToString()));

            options.AddPolicy(AppPolicies.ManagerOnly.Name(),
                policy => policy.RequireRole(
                    UserRole.Administrator.ToString(),
                    UserRole.Manager.ToString()));

            options.AddPolicy(AppPolicies.ActiveUser.Name(),
                policy => policy
                    .RequireAuthenticatedUser()
                    .RequireClaim("status", SystemUserStatus.Active.ToString()));

            options.DefaultPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });

        return services;
    }
}
