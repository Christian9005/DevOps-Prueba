using DevOps.Microservice.Api.Contracts;
using DevOps.Microservice.Api.Security;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace DevOps.Microservice.Test;

public sealed class DevOpsEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string ApiKey = "test-api-key";
    private const string JwtSecret = "test-jwt-secret-for-integration-tests-only";
    private readonly WebApplicationFactory<Program> _factory;

    public DevOpsEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, configuration) =>
            {
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["API_KEY"] = ApiKey,
                    ["JWT_SECRET"] = JwtSecret
                });
            });
        });
    }

    [Fact]
    public async Task PostDevOpsReturnsExpectedMessage()
    {
        using var client = _factory.CreateClient();
        using var request = CreatePostRequest(JwtFactory.Create(JwtSecret, TimeSpan.FromMinutes(5)));

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var body = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        Assert.True(body.RootElement.TryGetProperty("message", out var message));
        Assert.Equal("Hello Juan Perez your message will be sent", message.GetString());
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("PUT")]
    [InlineData("PATCH")]
    [InlineData("DELETE")]
    [InlineData("OPTIONS")]
    [InlineData("HEAD")]
    public async Task NonPostMethodReturnsError(string method)
    {
        using var client = _factory.CreateClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), "/DevOps");

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("ERROR", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task InvalidApiKeyIsRejected()
    {
        using var client = _factory.CreateClient();
        using var request = CreatePostRequest(JwtFactory.Create(JwtSecret, TimeSpan.FromMinutes(5)));
        request.Headers.Remove("X-Parse-REST-API-Key");
        request.Headers.Add("X-Parse-REST-API-Key", "wrong");

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task MissingJwtIsRejected()
    {
        using var client = _factory.CreateClient();
        using var request = CreatePostRequest(null);

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ReusedJwtIsRejected()
    {
        using var client = _factory.CreateClient();
        var jwt = JwtFactory.Create(JwtSecret, TimeSpan.FromMinutes(5));
        using var firstRequest = CreatePostRequest(jwt);
        using var secondRequest = CreatePostRequest(jwt);

        var first = await client.SendAsync(firstRequest);
        var second = await client.SendAsync(secondRequest);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task ExpiredJwtIsRejected()
    {
        using var client = _factory.CreateClient();
        using var request = CreatePostRequest(JwtFactory.Create(JwtSecret, TimeSpan.FromSeconds(-1)));

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static HttpRequestMessage CreatePostRequest(string? jwt)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/DevOps")
        {
            Content = JsonContent.Create(new
            {
                message = "This is a test",
                to = "Juan Perez",
                from = "Rita Asturia",
                timeToLifeSec = 45
            })
        };

        request.Headers.Add("X-Parse-REST-API-Key", ApiKey);
        if (jwt is not null)
        {
            request.Headers.Add("X-JWT-KWY", jwt);
        }

        return request;
    }
}
