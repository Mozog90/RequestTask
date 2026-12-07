using System.Net;
using System.Net.Http.Json;
using RequestTask.Api.Models;

namespace RequestTask.Api.Tests;

public class TicketPriorityUpdateTests : IClassFixture<TicketApiFactory>
{
    private readonly HttpClient _client;

    public TicketPriorityUpdateTests(TicketApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task UpdateTicketPriority_WithValidPriority_SavesChange()
    {
        var createResponse = await _client.PostAsJsonAsync("/tickets", new
        {
            Title = "Priority update test",
            Description = "Test saving a priority change.",
            Type = "Bug",
            Priority = "Low"
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var ticket = await createResponse.Content.ReadFromJsonAsync<Ticket>();
        Assert.NotNull(ticket);

        var updateResponse = await _client.PatchAsJsonAsync(
            $"/tickets/{ticket.Id}/priority", new { Priority = "  high  " });

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var getResponse = await _client.GetAsync($"/tickets/{ticket.Id}");
        var updated = await getResponse.Content.ReadFromJsonAsync<Ticket>();
        Assert.NotNull(updated);
        Assert.Equal("High", updated.Priority);
    }

    [Fact]
    public async Task UpdateTicketPriority_WithInvalidPriority_ReturnsBadRequest()
    {
        var createResponse = await _client.PostAsJsonAsync("/tickets", new
        {
            Title = "Invalid priority update test",
            Description = "Test priority validation.",
            Type = "Bug",
            Priority = "Medium"
        });

        var ticket = await createResponse.Content.ReadFromJsonAsync<Ticket>();
        Assert.NotNull(ticket);

        var updateResponse = await _client.PatchAsJsonAsync(
            $"/tickets/{ticket.Id}/priority", new { Priority = "Urgent" });
        Assert.Equal(HttpStatusCode.BadRequest, updateResponse.StatusCode);

        var getResponse = await _client.GetAsync($"/tickets/{ticket.Id}");
        var savedTicket = await getResponse.Content.ReadFromJsonAsync<Ticket>();
        Assert.NotNull(savedTicket);
        Assert.Equal("Medium", savedTicket.Priority);
    }

    [Fact]
    public async Task UpdateTicketPriority_WithUnknownId_ReturnsNotFound()
    {
        var unknownId = Guid.NewGuid();
        var response = await _client.PatchAsJsonAsync(
            $"/tickets/{unknownId}/priority", new { Priority = "High" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateTicketPriority_UpdatedTicketAppearsInPriorityFilter()
    {
        var createResponse = await _client.PostAsJsonAsync("/tickets", new
        {
            Title = "Filter after update test",
            Description = "Verify updated priority affects filtering.",
            Type = "Feature",
            Priority = "Low"
        });
        var ticket = await createResponse.Content.ReadFromJsonAsync<Ticket>();
        Assert.NotNull(ticket);

        var updateResponse = await _client.PatchAsJsonAsync(
            $"/tickets/{ticket.Id}/priority", new { Priority = "High" });
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var filterResponse = await _client.GetAsync("/tickets?priority=High");
        Assert.Equal(HttpStatusCode.OK, filterResponse.StatusCode);
        var matchingTickets = await filterResponse.Content.ReadFromJsonAsync<List<Ticket>>();
        Assert.NotNull(matchingTickets);
        Assert.Contains(matchingTickets, item => item.Id == ticket.Id);
    }
}
