using Core.Interfaces;
using Infrastructure.Data;
using Infrastructure.Data.DataSeed;
using Microsoft.EntityFrameworkCore;
using API.Middleware;
using StackExchange.Redis;
using Infrastructure.Services;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddSingleton<IConnectionMultiplexer>(config =>
{
    var connstring=builder.Configuration.GetConnectionString("Redis")??
    throw new Exception("cannot find redis connection string ");
    var configuration= ConfigurationOptions.Parse(connstring,true);
    return ConnectionMultiplexer.Connect(configuration);

}

);
builder.Services.AddSingleton<ICartService,CartService>();


// Register repositories
builder.Services.AddScoped<IproductReposatory, ProductReposatory>();
builder.Services.AddScoped(typeof(IGenericReposatory<>), typeof(GenericReposatory<>));
// Database configuration
builder.Services.AddDbContext<storeContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// 🔹 Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhostOnly", policy =>
    {
        policy
            .SetIsOriginAllowed(origin =>
                origin.StartsWith("http://localhost") ||
                origin.StartsWith("https://localhost"))
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });

    options.AddPolicy("AllowProductionClient", policy =>
    {
        policy
            .WithOrigins("https://samstore.com") // 👈 غيّر دا للدومين الحقيقي بتاعك لما ترفع
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseCors("AllowLocalhostOnly"); // 👈 يسمح لأي localhost أثناء التطوير
}
else
{
    app.UseCors("AllowProductionClient"); // 👈 يسمح بس للدومين بتاع الموقع الفعلي
}

app.UseHttpsRedirection();

app.MapControllers();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

// 🔹 Apply migrations & seeding
try
{
    using var scope = app.Services.CreateScope();
    var service = scope.ServiceProvider;
    var context = service.GetRequiredService<storeContext>();
    await context.Database.MigrateAsync();
    await StoreContextSeed.SeedAsync(context);
}
catch (Exception ex)
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "An error occurred during migration");
}

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
