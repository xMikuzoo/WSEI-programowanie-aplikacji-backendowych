using System.Net;
using System.Net.Http.Json;
using System.Text;
using AppCore.Reports;

namespace Tests.Integration;

public class ReportsControllerTests : IClassFixture<ParkingAppTestFactory>
{
    private readonly ParkingAppTestFactory _factory;

    public ReportsControllerTests(ParkingAppTestFactory factory) => _factory = factory;

    private static (DateTime from, DateTime to) DefaultRange =>
        (DateTime.UtcNow.AddDays(-31), DateTime.UtcNow);

    [Fact]
    public async Task Reports_WithoutToken_ReturnsUnauthorized()
    {
        using var client = _factory.CreateClient();
        var (from, to) = DefaultRange;

        var response = await client.GetAsync(
            $"/api/reports/revenue?from={from:O}&to={to:O}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Reports_AsRegisteredUser_ReturnsForbidden()
    {
        using var client = _factory.CreateClient();
        await AuthHelper.AuthenticateAsync(client, "user@app.pl", "User@123!");
        var (from, to) = DefaultRange;

        var response = await client.GetAsync(
            $"/api/reports/revenue?from={from:O}&to={to:O}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Revenue_AsManager_ReturnsJsonWithSeededRows()
    {
        using var client = _factory.CreateClient();
        await AuthHelper.AuthenticateAsync(client, "manager@app.pl", "Manager@123!");
        var (from, to) = DefaultRange;

        var report = await client.GetFromJsonAsync<RevenueReport>(
            $"/api/reports/revenue?from={from:O}&to={to:O}&period=Daily");

        Assert.NotNull(report);
        Assert.True(report!.TotalSessions > 0, "Expected seeded historical sessions to produce rows.");
        Assert.True(report.TotalRevenue > 0m);
    }

    [Fact]
    public async Task Revenue_AsAdmin_ReturnsCsvWithHeader()
    {
        using var client = _factory.CreateClient();
        await AuthHelper.AuthenticateAsync(client, "admin@app.pl", "Admin@123!");
        var (from, to) = DefaultRange;

        var response = await client.GetAsync(
            $"/api/reports/revenue?from={from:O}&to={to:O}&format=Csv");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/csv", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("PeriodStart;SessionCount;Revenue", body);
        Assert.Contains("TOTAL;", body);
    }

    [Fact]
    public async Task Revenue_AsManager_ReturnsPdfWithSignature()
    {
        using var client = _factory.CreateClient();
        await AuthHelper.AuthenticateAsync(client, "manager@app.pl", "Manager@123!");
        var (from, to) = DefaultRange;

        var response = await client.GetAsync(
            $"/api/reports/revenue?from={from:O}&to={to:O}&format=Pdf");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
        var bytes = await response.Content.ReadAsByteArrayAsync();
        Assert.True(bytes.Length > 500, "PDF should be non-trivial in size.");
        // PDF magic: %PDF
        Assert.Equal("%PDF", Encoding.ASCII.GetString(bytes.AsSpan(0, 4)));
    }

    [Fact]
    public async Task Sessions_FilterByLicensePlate_ReturnsOnlyMatching()
    {
        using var client = _factory.CreateClient();
        await AuthHelper.AuthenticateAsync(client, "manager@app.pl", "Manager@123!");
        var (from, to) = DefaultRange;

        var report = await client.GetFromJsonAsync<SessionReport>(
            $"/api/reports/sessions?from={from:O}&to={to:O}&licensePlate=KR12345");

        Assert.NotNull(report);
        Assert.All(report!.Rows, r => Assert.Equal("KR12345", r.LicensePlate));
    }

    [Fact]
    public async Task Occupancy_ReturnsOneRowPerHourInRange()
    {
        using var client = _factory.CreateClient();
        await AuthHelper.AuthenticateAsync(client, "manager@app.pl", "Manager@123!");
        var from = DateTime.UtcNow.AddHours(-24);
        var to = DateTime.UtcNow;

        var report = await client.GetFromJsonAsync<OccupancyReport>(
            $"/api/reports/occupancy?from={from:O}&to={to:O}");

        Assert.NotNull(report);
        // 24h range, hour-aligned → 25 rows (inclusive endpoints aligned to the hour).
        Assert.InRange(report!.Rows.Count, 24, 25);
    }

    [Fact]
    public async Task Revenue_InvalidRange_ReturnsBadRequest()
    {
        using var client = _factory.CreateClient();
        await AuthHelper.AuthenticateAsync(client, "manager@app.pl", "Manager@123!");
        var to = DateTime.UtcNow.AddDays(-10);
        var from = DateTime.UtcNow; // intentionally inverted

        var response = await client.GetAsync(
            $"/api/reports/revenue?from={from:O}&to={to:O}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
