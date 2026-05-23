using AppCore;
using Infrastructure;
using Infrastructure.EntityFramework.Context;
using Infrastructure.Security;
using Infrastructure.Seeders;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using WebApi.Exceptions;

namespace WebApi;

public partial class Program
{
    public static async Task Main(string[] args)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        builder.Services.AddAppCoreModule(builder.Configuration);
        builder.Services.AddParkingEfModule(builder.Configuration);

        builder.Services.AddSingleton<JwtSettings>();
        builder.Services.AddJwt(new JwtSettings(builder.Configuration));

        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<ProblemDetailsExceptionHandler>();

        var app = builder.Build();

        app.UseExceptionHandler();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();

            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ParkingDbContext>();
            if (db.Database.IsRelational())
                await db.Database.MigrateAsync();
            else
                await db.Database.EnsureCreatedAsync();

            var seeders = scope.ServiceProvider
                .GetServices<IDataSeeder>()
                .OrderBy(s => s.Order);
            foreach (var seeder in seeders)
                await seeder.SeedAsync();
        }

        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        await app.RunAsync();
    }
}
