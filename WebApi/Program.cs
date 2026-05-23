using AppCore;
using AppCore.Repositories;
using Infrastructure.Memory;
using WebApi.Exceptions;

namespace WebApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddAuthorization();

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        builder.Services.AddAppCoreModule(builder.Configuration);

        builder.Services.AddSingleton<IVehicleRepository, InMemoryVehicleRepository>();
        builder.Services.AddSingleton<IParkingSessionRepository, InMemoryParkingSessionRepository>();
        builder.Services.AddSingleton<IParkingGateRepository, InMemoryParkingGateRepository>();
        builder.Services.AddSingleton<IParkingTariffRepository, InMemoryParkingTariffRepository>();
        builder.Services.AddSingleton<ICameraCaptureRepository, InMemoryCameraCaptureRepository>();
        builder.Services.AddSingleton<IParkingUnitOfWork, MemoryParkingUnitOfWork>();
        builder.Services.AddSingleton<IParkingGateService, MemoryParkingGateService>();

        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<ProblemDetailsExceptionHandler>();

        var app = builder.Build();

        app.UseExceptionHandler();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.MapGet("/api/vehicles/{licensePlate}", async (IVehicleRepository repository, string licensePlate) =>
            {
                var vehicle = await repository.FindByLicensePlateAsync(licensePlate);
                return vehicle is not null ? Results.Ok(vehicle) : Results.NotFound();
            })
            .WithName("GetVehicleByLicensePlate");

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }
}
