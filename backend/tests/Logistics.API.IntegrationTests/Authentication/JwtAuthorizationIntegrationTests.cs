using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Logistics.Application.DTOs.Auth;
using Logistics.Infrastructure.Persistence.Seed;
using Xunit;

namespace Logistics.API.IntegrationTests.Authentication;

public sealed class JwtAuthorizationIntegrationTests(LogisticsApiFactory factory)
    : IClassFixture<LogisticsApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    // 🔹 [Oscar Herrera] Escenario negativo obligatorio: endpoints protegidos deben retornar HTTP 401 sin JWT válido.
    [Theory]
    [InlineData("GET", "/api/reports/sales")]
    [InlineData("GET", "/api/cities")]
    [InlineData("GET", "/api/parameters")]
    [InlineData("GET", "/api/billing/1000001/waybill")]
    [InlineData("POST", "/api/shipments")]
    public async Task ProtectedEndpoints_WithoutJwt_ShouldReturn401Unauthorized(string method, string url)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), url);
        if (method == "POST")
            request.Content = JsonContent.Create(new { });

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // 🔹 [Oscar Herrera] Verifica el flujo completo de login contra el usuario seeded y acceso a /api/auth/me con Bearer JWT.
    [Fact]
    public async Task Login_WithSeededUser_ShouldReturnJwtAndAuthorizeMeEndpoint()
    {
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Username = DatabaseSeeder.DefaultUsername,
            Password = DatabaseSeeder.DefaultPassword
        });

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var auth = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(auth);
        Assert.False(string.IsNullOrWhiteSpace(auth.AccessToken));

        using var meRequest = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        meRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);

        var meResponse = await _client.SendAsync(meRequest);
        Assert.Equal(HttpStatusCode.OK, meResponse.StatusCode);
    }
}
