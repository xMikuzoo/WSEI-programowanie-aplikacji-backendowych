using System.Net.Http.Headers;
using System.Net.Http.Json;
using AppCore.DTOs.Auth;

namespace Tests.Integration;

internal static class AuthHelper
{
    public static async Task<string> LoginAndGetTokenAsync(HttpClient client, string email, string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginDto
        {
            Email = email,
            Password = password
        });
        response.EnsureSuccessStatusCode();
        var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        return auth!.AccessToken;
    }

    public static async Task AuthenticateAsync(HttpClient client, string email, string password)
    {
        var token = await LoginAndGetTokenAsync(client, email, password);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }
}
