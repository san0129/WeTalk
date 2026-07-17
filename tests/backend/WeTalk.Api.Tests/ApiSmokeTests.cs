using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace WeTalk.Api.Tests;

public sealed class ApiSmokeTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ApiSmokeTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task LiveHealthCheck_DoesNotRequireDependencies()
    {
        using var response = await _client.GetAsync("/health/live");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ApiRoot_ReturnsOk()
    {
        using var response = await _client.GetAsync("/api");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
