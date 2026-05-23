using System.Net;
using System.Net.Http.Json;
using AppCore.DTOs;
using AppCore.Models;
using AppCore.Models.Enums;

namespace Tests.Integration;

public class CameraCapturesTests : IClassFixture<ParkingAppTestFactory>
{
    private readonly ParkingAppTestFactory _factory;

    public CameraCapturesTests(ParkingAppTestFactory factory) => _factory = factory;

    [Fact]
    public async Task AddCapture_ToNonexistentGate_ReturnsBadRequestProblemDetails()
    {
        using var client = _factory.CreateClient();
        await AuthHelper.AuthenticateAsync(client, "operator@app.pl", "Operator@123!");

        var dto = new CreateCameraCaptureDto("KR99999", "Skoda", "Blue", CaptureType.Entry);
        var response = await client.PostAsJsonAsync($"/api/gates/{Guid.NewGuid()}/captures", dto);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AddCapture_ToSeededGate_ReturnsCreatedAndListed()
    {
        using var client = _factory.CreateClient();
        await AuthHelper.AuthenticateAsync(client, "operator@app.pl", "Operator@123!");

        var gates = await client.GetFromJsonAsync<PagedResult<ParkingGateDto>>("/api/gates?page=1&size=10");
        var entryGate = gates!.Items.First(g => g.Name == "Entry Gate");

        var dto = new CreateCameraCaptureDto("KR12345", "Toyota", "Red", CaptureType.Entry);
        var add = await client.PostAsJsonAsync($"/api/gates/{entryGate.Id}/captures", dto);
        Assert.Equal(HttpStatusCode.Created, add.StatusCode);

        var list = await client.GetFromJsonAsync<List<CameraCaptureDto>>($"/api/gates/{entryGate.Id}/captures");
        Assert.NotNull(list);
        Assert.Contains(list!, c => c.LicensePlate == "KR12345");
    }
}
