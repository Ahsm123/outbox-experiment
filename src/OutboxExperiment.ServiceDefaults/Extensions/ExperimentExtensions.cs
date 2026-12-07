using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OutboxExperiment.ServiceDefaults.Experiment;

namespace OutboxExperiment.ServiceDefaults.Extensions;

public static class ExperimentExtensions
{
    public static IServiceCollection AddExperiment(this IServiceCollection services, IConfiguration configuration)
    {
        var variant = configuration["Experiment:Variant"]
            ?? throw new InvalidOperationException("Missing Experiment:Variant");
        var crashAt = configuration["Experiment:CrashAt"]
            ?? throw new InvalidOperationException("Missing Experiment:CrashAt");

        services.AddSingleton(new ExperimentSettings(Enum.Parse<Variant>(variant), Enum.Parse<CrashPoint>(crashAt)));
        services.AddSingleton<CrashInjector>();
        return services;
    }
}
