using System.Net;
using System.Net.Http.Json;
using AppCore.DTOs;
using AppCore.Models;
using AppCore.Models.Enums;

namespace Tests.Integration;

public class GatesControllerTests : IClassFixture<ParkingAppTestFactory>
{
    private readonly ParkingAppTestFactory _factory;

    public GatesControllerTests(ParkingAppTestFactory factory) => _factory = factory;

    [Fact]
    public async Task GetAllGates_WithoutToken_ReturnsUnauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/gates");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetAllGates_AsRegisteredUser_ReturnsSeededGates()
    {
        using var client = _factory.CreateClient();
        await AuthHelper.AuthenticateAsync(client, "user@app.pl", "User@123!");

        var response = await client.GetAsync("/api/gates");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var paged = await response.Content.ReadFromJsonAsync<PagedResult<ParkingGateDto>>();
        Assert.NotNull(paged);
        Assert.True(paged!.TotalCount >= 2, "Seeded gates should be present.");
    }

    [Fact]
    public async Task GetGate_UnknownId_ReturnsNotFound()
    {
        using var client = _factory.CreateClient();
        await AuthHelper.AuthenticateAsync(client, "user@app.pl", "User@123!");

        var response = await client.GetAsync($"/api/gates/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateGate_AsRegisteredUser_ReturnsForbidden()
    {
        using var client = _factory.CreateClient();
        await AuthHelper.AuthenticateAsync(client, "user@app.pl", "User@123!");

        var response = await client.PostAsJsonAsync("/api/gates", new CreateGateDto(
            "Side Gate", GateType.Entry, "East Wing", true));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreateGate_AsOperator_ReturnsCreatedAndIsRetrievable()
    {
        using var client = _factory.CreateClient();
        await AuthHelper.AuthenticateAsync(client, "operator@app.pl", "Operator@123!");

        var dto = new CreateGateDto("Side Gate", GateType.Both, "West Wing", true);
        var create = await client.PostAsJsonAsync("/api/gates", dto);

        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var created = await create.Content.ReadFromJsonAsync<ParkingGateDto>();
        Assert.NotNull(created);
        Assert.Equal(dto.Name, created!.Name);

        var fetch = await client.GetAsync($"/api/gates/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, fetch.StatusCode);
    }
}
