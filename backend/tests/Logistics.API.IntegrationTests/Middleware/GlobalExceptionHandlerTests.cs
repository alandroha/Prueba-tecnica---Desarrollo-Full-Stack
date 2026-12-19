using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Logistics.Application.DTOs.Auth;
using Logistics.Application.DTOs.Shipments;
using Logistics.Infrastructure.Persistence.Seed;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Logistics.API.IntegrationTests.Middleware;

public sealed class GlobalExceptionHandlerTests(LogisticsApiFactory factory)
    : IClassFixture<LogisticsApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    // 🔹 [Oscar Herrera] Escenarios negativos obligatorios: valor declarado $1.500.001 o volumen 1.35 m³ deben retornar 422 ProblemDetails.
    [Theory]
    [InlineData(1.5, 1.0, 0.9, 80_000)]
    [InlineData(0.4, 0.3, 0.2, 1_500_001)]
    public async Task CreateShipment_WhenBusinessRuleViolated_ShouldReturn422ProblemDetails(
        decimal lengthM,
        decimal widthM,
        decimal heightM,
        decimal declaredValue)
    {
        var token = await AuthenticateAsync();

        var payload = new CreateShipmentRequest
        {
            Sender = new ParticipantRequest
            {
                DocumentType = "CC",
                DocumentNumber = "10203040",
                FirstName = "Carlos",
                LastName = "Gómez",
                CityCode = "BOG",
                Address = "Calle 100 # 15-20",
                Phone = "3101234567"
            },
            Recipient = new ParticipantRequest
            {
                DocumentType = "CC",
                DocumentNumber = "50607080",
                FirstName = "María",
                LastName = "López",
                CityCode = "MDE",
                Address = "Carrera 43A # 14-20",
                Phone = "3209876543"
            },
            Package = new PackageRequest
            {
                LengthM = lengthM,
                WidthM = widthM,
                HeightM = heightM,
                WeightKg = 4m,
                DeclaredValue = declaredValue
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/shipments")
        {
            Content = JsonContent.Create(payload)
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(422, problem.Status);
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
