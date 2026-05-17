using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors();

// Serve frontend
app.UseDefaultFiles();
app.UseStaticFiles();


// ✅ FORECAST API (DATE BASED)
app.MapGet("/weatherforecast", async (HttpContext context) =>
{
    var config = context.RequestServices.GetRequiredService<IConfiguration>();

    var city = context.Request.Query["city"].ToString();
    var date = context.Request.Query["date"].ToString();

    if (string.IsNullOrEmpty(city) || string.IsNullOrEmpty(date))
        return Results.BadRequest("City and Date required");

    var apiKey = config["WeatherApiKey"];
    var client = new HttpClient();

    var url = $"https://api.openweathermap.org/data/2.5/forecast?q={city}&appid={apiKey}&units=metric";

    var response = await client.GetAsync(url);

    if (!response.IsSuccessStatusCode)
        return Results.Problem("City not found or API error");

    var json = await response.Content.ReadFromJsonAsync<JsonElement>();

    var list = json.GetProperty("list");

    var results = new List<object>();

    foreach (var item in list.EnumerateArray())
    {
        var dt = item.GetProperty("dt_txt").GetString();

        // Match selected date
        if (dt.StartsWith(date))
        {
            results.Add(new
            {
                date = dt,
                temperatureC = item.GetProperty("main").GetProperty("temp").GetDouble(),
                description = item.GetProperty("weather")[0].GetProperty("description").GetString()
            });
        }
    }

    return Results.Json(results);
});

app.Run();