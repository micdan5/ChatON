using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();

// ---------------------------------------------------------------------------
// Samsung-style auth and profile endpoints for WinRT ChatON client
// ---------------------------------------------------------------------------

// Handles: https://auth.samsungosp.com/auth/oauth2/token?grant_type=authorization_code&code=...&client_id=...&client_secret=...
app.MapPost("/auth/oauth2/token", (
    string? grant_type,
    string? code,
    string? client_id,
    string? client_secret) =>
{
    // Minimal fake response with the fields the client expects
    var payload = new
    {
        access_token = "FAKE_ACCESS_TOKEN",
        userId = "1234567890"
    };
    return Results.Json(payload);
});

// Handles: http://api.samsungosp.net/v2/profile/user/user/{UserID}
app.MapGet("/v2/profile/user/user/{userId}", (string userId) =>
{
    var xml = $"""<profile><loginID>test-{userId}@example.com</loginID><countryCode>US</countryCode></profile>""";
    return Results.Text(xml, "application/xml", Encoding.UTF8);
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
