using BowlingLeague.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register the EF Core DbContext so we can query the SQLite database.
// It reads the connection string named "BowlingLeague" from appsettings.json.
builder.Services.AddDbContext<BowlingLeagueContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("BowlingLeague")));

// We don't really need OpenAPI/Swagger for this small assignment,
// but leaving it in can make it easier to inspect the API interactively.
builder.Services.AddOpenApi();

// Allow the React dev server (on port 5173) to call this API.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Enable the CORS policy we registered above.
app.UseCors("AllowFrontend");

// For this class project, HTTP is fine, so you can disable HTTPS redirection
// if it gets in your way when calling the API from the React app.
// #TODO: If you deploy this anywhere real, re-enable HTTPS and configure certificates.
// app.UseHttpsRedirection();

// Minimal-API endpoint that returns all bowlers who are on the Marlins or Sharks teams.
// It projects the EF entities into a simple DTO tailored to the frontend's needs.
app.MapGet("/api/bowlers", async (BowlingLeagueContext db) =>
{
    var targetTeams = new[] { "Marlins", "Sharks" };

    // First ask EF for simple entities, with simple ordering it can translate.
    var bowlerEntities = await db.Bowlers
        .Include(b => b.Team)
        .Where(b => b.Team != null && targetTeams.Contains(b.Team.TeamName))
        .OrderBy(b => b.Team!.TeamName)
        .ThenBy(b => b.BowlerLastName)
        .ThenBy(b => b.BowlerFirstName)
        .ToListAsync();

    // Then, in memory, shape them into the DTOs the frontend expects.
    var bowlers = bowlerEntities
        .Select(b => new BowlerDto(
            FullName: $"{b.BowlerFirstName} {b.BowlerMiddleInit} {b.BowlerLastName}".Replace("  ", " ").Trim(),
            TeamName: b.Team!.TeamName,
            Address: b.BowlerAddress ?? string.Empty,
            City: b.BowlerCity ?? string.Empty,
            State: b.BowlerState ?? string.Empty,
            Zip: b.BowlerZip ?? string.Empty,
            PhoneNumber: b.BowlerPhoneNumber ?? string.Empty
        ))
        .ToList();

    return Results.Ok(bowlers);
})
.WithName("GetBowlersForMarlinsAndSharks");

app.Run();

// This DTO is the shape of data that the frontend will receive.
// Keeping it separate from the EF entities avoids over-coupling the API to the database schema.
public record BowlerDto(
    string FullName,
    string TeamName,
    string Address,
    string City,
    string State,
    string Zip,
    string PhoneNumber
);

