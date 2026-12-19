using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Logistics.Application.DTOs.Auth;
using Logistics.Application.DTOs.Cities;
using Logistics.Application.DTOs.Parameters;
using Logistics.Infrastructure.Persistence.Seed;
using Xunit;

namespace Logistics.API.IntegrationTests.Controllers;

public sealed class EndpointsIntegrationTests(LogisticsApiFactory factory)
    : IClassFixture<LogisticsApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task CitiesAndParameters_WithValidJwt_ShouldReturnOkWithConfiguredData()
    {
        var token = await AuthenticateAsync();

        using var citiesReq = new HttpRequestMessage(HttpMethod.Get, "/api/cities");
        citiesReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var citiesRes = await _client.SendAsync(citiesReq);

        Assert.Equal(HttpStatusCode.OK, citiesRes.StatusCode);
        var cities = await citiesRes.Content.ReadFromJsonAsync<List<CityResponse>>();
        Assert.NotNull(cities);
        Assert.Contains(cities, c => c.Code == "BOG");

        using var paramsReq = new HttpRequestMessage(HttpMethod.Get, "/api/parameters");
        paramsReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var paramsRes = await _client.SendAsync(paramsReq);

        Assert.Equal(HttpStatusCode.OK, paramsRes.StatusCode);
        var parameters = await paramsRes.Content.ReadFromJsonAsync<LiquidationParametersResponse>();
        Assert.NotNull(parameters);
        Assert.Equal(45_000m, parameters.BaseRate);
        Assert.Equal(19m, parameters.VatPercentage);
    }

    private async Task<string> AuthenticateAsync()
    {
        var res = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Username = DatabaseSeeder.DefaultUsername,
            Password = DatabaseSeeder.DefaultPassword
        });
        var auth = await res.Content.ReadFromJsonAsync<LoginResponse>();
        return auth!.AccessToken;
    }
}
