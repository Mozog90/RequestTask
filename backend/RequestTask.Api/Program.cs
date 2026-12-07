
using Microsoft.EntityFrameworkCore;
using RequestTask.Api.Data;
using RequestTask.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// Connect Entity Framework Core to PostgreSQL
builder.Services.AddDbContext<RequestTaskDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("RequestTask")
    ));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Health-check endpoint
app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        status = "Healthy",
        application = "RequestTask API"
    });
})
.WithName("GetHealth");

// Create a ticket and save it to PostgreSQL
app.MapPost("/tickets", async (
    CreateTicketRequest request,
    RequestTaskDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(request.Title) ||
        string.IsNullOrWhiteSpace(request.Description) ||
        string.IsNullOrWhiteSpace(request.Type))
    {
        return Results.BadRequest(
            "Title, description, and type are required.");
    }

    var ticket = new Ticket
    {
        Title = request.Title.Trim(),
        Description = request.Description.Trim(),
        Type = request.Type.Trim(),
        Priority = string.IsNullOrWhiteSpace(request.Priority)
            ? "Medium"
            : request.Priority.Trim()
    };

    db.Tickets.Add(ticket);
    await db.SaveChangesAsync();

    return Results.Created($"/tickets/{ticket.Id}", ticket);
})
.WithName("CreateTicket");



// Retrieve all tickets, optionally filtered by status and priority
app.MapGet("/tickets", async (
    string? status,
    string? priority,
    RequestTaskDbContext db) =>
{
    IQueryable<Ticket> query = db.Tickets;

    if (status is not null)
    {
        string[] allowedStatuses =
        [
            "Submitted",
            "Triaging",
            "Awaiting Assignment",
            "In Development",
            "In QA",
            "Completed",
            "Needs Information",
            "Rejected"
        ];

        var matchingStatus = allowedStatuses.FirstOrDefault(
            value => value.Equals(
                status.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (matchingStatus is null)
        {
            return Results.BadRequest("Invalid ticket status.");
        }

        query = query.Where(ticket => ticket.Status == matchingStatus);
    }

    if (priority is not null)
    {
        string[] allowedPriorities = ["Low", "Medium", "High"];

        var matchingPriority = allowedPriorities.FirstOrDefault(
            value => value.Equals(
                priority.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (matchingPriority is null)
        {
            return Results.BadRequest("Invalid ticket priority.");
        }

        query = query.Where(ticket => ticket.Priority == matchingPriority);
    }

    var tickets = await query.ToListAsync();

    var sortedTickets = tickets
        .OrderByDescending(ticket => ticket.CreatedAt)
        .ToList();

    return Results.Ok(sortedTickets);
})
.WithName("GetAllTickets");


// Retrieve a ticket from PostgreSQL
app.MapGet("/tickets/{id:guid}", async (
    Guid id,
    RequestTaskDbContext db) =>
{
    var ticket = await db.Tickets.FindAsync(id);

    if (ticket is null)
    {
        return Results.NotFound("Ticket not found.");
    }

    return Results.Ok(ticket);
})
.WithName("GetTicket");


app.MapPatch("/tickets/{id:guid}/status", async (
    Guid id,
    UpdateTicketStatusRequest request,
    RequestTaskDbContext db) =>
{
    string[] allowedStatuses =
    [
        "Submitted",
        "Triaging",
        "Awaiting Assignment",
        "In Development",
        "In QA",
        "Completed",
        "Needs Information",
        "Rejected"
    ];

    var newStatus = allowedStatuses.FirstOrDefault(
        status => status.Equals(
            request.Status?.Trim(),
            StringComparison.OrdinalIgnoreCase));

    if (newStatus is null)
    {
        return Results.BadRequest("Invalid ticket status.");
    }

    var ticket = await db.Tickets.FindAsync(id);

    if (ticket is null)
    {
        return Results.NotFound("Ticket not found.");
    }

    ticket.Status = newStatus;
    await db.SaveChangesAsync();

    return Results.Ok(ticket);
})
.WithName("UpdateTicketStatus");


// Update the priority of an existing ticket
app.MapPatch("/tickets/{id:guid}/priority", async (
    Guid id,
    UpdateTicketPriorityRequest request,
    RequestTaskDbContext db) =>
{
    string[] allowedPriorities = ["Low", "Medium", "High"];

    var newPriority = allowedPriorities.FirstOrDefault(
        value => value.Equals(
            request.Priority?.Trim(),
            StringComparison.OrdinalIgnoreCase));

    if (newPriority is null)
    {
        return Results.BadRequest("Invalid ticket priority.");
    }

    var ticket = await db.Tickets.FindAsync(id);

    if (ticket is null)
    {
        return Results.NotFound("Ticket not found.");
    }

    ticket.Priority = newPriority;
    await db.SaveChangesAsync();

    return Results.Ok(ticket);
})
.WithName("UpdateTicketPriority");


app.Run();

record CreateTicketRequest(
    string? Title,
    string? Description,
    string? Type,
    string? Priority
);

record UpdateTicketStatusRequest(string? Status);

record UpdateTicketPriorityRequest(string? Priority);
public partial class Program { }
