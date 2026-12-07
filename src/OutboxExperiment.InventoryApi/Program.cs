using System.Reflection;
using DbUp;
using Npgsql;
using OutboxExperiment.Contracts.Events;
using OutboxExperiment.InventoryApi.Data;
using OutboxExperiment.InventoryApi.Messaging;
using OutboxExperiment.InventoryApi.Services;
using OutboxExperiment.ServiceDefaults.Extensions;
using OutboxExperiment.ServiceDefaults.Messaging;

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
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();

// Services
builder.Services.AddScoped<IInventoryService, InventoryService>();

// Messaging
builder.Services.AddScoped<IMessageHandler<OrderPlacedEvent>, OrderPlacedHandler>();
builder.Services.AddHostedService<OrderPlacedWorker>();

builder.Services.AddHealthChecks();

var app = builder.Build();
app.MapHealthChecks("health");
app.Run();
return 0;

public partial class Program;
