using System.Reflection;
using DbUp;
using Npgsql;
using OutboxExperiment.OrderApi.Data;
using OutboxExperiment.OrderApi.Messaging;
using OutboxExperiment.OrderApi.Services;
using OutboxExperiment.OrderApi.Workers;
using OutboxExperiment.ServiceDefaults.Extensions;

var builder = WebApplication.CreateBuilder(args);

var dbConnection = builder.Configuration.GetConnectionString("Database")
    ?? throw new InvalidOperationException("Missing ConnectionStrings:Database");

if (args.Contains("migrate"))
{
    var upgrade = DeployChanges.To
        .PostgresqlDatabase(dbConnection)
        .WithScriptsEmbeddedInAssembly(Assembly.GetExecutingAssembly())
        .LogToConsole()
        .Build()
        .PerformUpgrade();

    return upgrade.Successful ? 0 : 1;
}

Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

// Shared
builder.AddServiceDefaults();
builder.Services.AddExperiment(builder.Configuration);
await builder.Services.AddRabbitMqAsync(builder.Configuration);

// Data
builder.Services.AddSingleton(NpgsqlDataSource.Create(dbConnection));
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOutboxRepository, OutboxRepository>();

// Services
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IOutboxRelayService, OutboxRelayService>();

// Messaging
builder.Services.AddSingleton<IOrderPlacedPublisher, OrderPlacedPublisher>();

// Workers
builder.Services.AddHostedService<OutboxRelayWorker>();

builder.Services.AddControllers();
builder.Services.AddHealthChecks();

var app = builder.Build();
app.MapControllers();
app.MapHealthChecks("health");
app.Run();
return 0;

public partial class Program;
