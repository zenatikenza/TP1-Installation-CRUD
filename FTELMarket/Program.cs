using FTELMarket.Data;
using FTELMarket.Services;
using FTELMarket.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog();

    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

    builder.Services.AddControllers();

    builder.Services.AddOptions<FlakySettings>()
        .BindConfiguration(nameof(FlakySettings))
        .ValidateDataAnnotations()
        .ValidateOnStart();

    builder.Services.AddHttpClient<FlakyService>((sp, client) =>
    {
        var settings = sp.GetRequiredService<IOptions<FlakySettings>>().Value;
        client.BaseAddress = new Uri(settings.BaseAddress);
    })
    .AddStandardResilienceHandler();

    builder.Services.AddOpenApi();

    // Autoriser le front sur http://localhost:3000
    builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
            policy.WithOrigins("http://localhost:3000")
                  .AllowAnyHeader()
                  .AllowAnyMethod());
    });

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseCors();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "L'application s'est arrêtée de manière inattendue.");
}
finally
{
    Log.CloseAndFlush();
}