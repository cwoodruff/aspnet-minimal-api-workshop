using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Roastery.Tests;

public class OrderApiTests(RoasteryFactory factory) : IClassFixture<RoasteryFactory>
{
    private HttpClient NewClient() =>
        factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    [Fact]
    public async Task Anonymous_can_read_menu()
    {
        var response = await NewClient().GetAsync("/api/v1/products");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Customer_cannot_change_order_status()
    {
        var client = NewClient().AsCustomer(1);
        var response = await client.PutAsJsonAsync("/api/v1/orders/1/status", new { status = "Roasting" });
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Staff_can_change_order_status()
    {
        var client = NewClient().AsStaff();
        var response = await client.PutAsJsonAsync("/api/v1/orders/1/status", new { status = "Roasting" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Illegal_transition_returns_409_problem()
    {
        var client = NewClient().AsStaff();
        var response = await client.PutAsJsonAsync("/api/v1/orders/2/status", new { status = "PickedUp" });
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }
}
