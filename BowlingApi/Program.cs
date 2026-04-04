using Microsoft.Data.Sqlite;
using BowlingApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Configure CORS to allow requests from the Vite dev server
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors();

// GET /api/bowlers - Returns bowlers from the Marlins and Sharks teams
app.MapGet("/api/bowlers", () =>
{
    var dbPath = Path.Combine(AppContext.BaseDirectory, "BowlingLeague.sqlite");
    var bowlers = new List<Bowler>();

    using var connection = new SqliteConnection($"Data Source={dbPath}");
    connection.Open();

    var command = connection.CreateCommand();
    command.CommandText = @"
        SELECT b.BowlerFirstName, b.BowlerMiddleInit, b.BowlerLastName,
               t.TeamName, b.BowlerAddress, b.BowlerCity,
               b.BowlerState, b.BowlerZip, b.BowlerPhoneNumber
        FROM Bowlers b
        JOIN Teams t ON b.TeamID = t.TeamID
        WHERE t.TeamName IN ('Marlins', 'Sharks')
        ORDER BY t.TeamName, b.BowlerLastName";

    using var reader = command.ExecuteReader();
    while (reader.Read())
    {
        bowlers.Add(new Bowler(
            reader.GetString(0),
            reader.IsDBNull(1) ? "" : reader.GetString(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.IsDBNull(4) ? "" : reader.GetString(4),
            reader.IsDBNull(5) ? "" : reader.GetString(5),
            reader.IsDBNull(6) ? "" : reader.GetString(6),
            reader.IsDBNull(7) ? "" : reader.GetString(7),
            reader.IsDBNull(8) ? "" : reader.GetString(8)
        ));
    }

    return Results.Ok(bowlers);
});

app.Run();
