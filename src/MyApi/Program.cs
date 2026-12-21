using MyApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<GreetingService>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));

app.MapGet("/api/greetings/{name}", (string name, GreetingService greetings) =>
{
    try
    {
        return Results.Ok(new { message = greetings.Greet(name) });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.Run();

// Makes the entry point visible to the integration tests.
public partial class Program { }
