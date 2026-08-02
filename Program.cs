var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => new {
    App = "esports-tournament-matchmaker-dotnet8-blazor-v2026-b51",
    Category = "Esports League Tournament & Matchmaking Engine",
    Tech = "C# / .NET 8 Web API & Blazor Assembly",
    Status = "OPERATIONAL"
});

app.Run();
