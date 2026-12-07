using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace OutboxExperiment.ServiceDefaults.Extensions;

public static class ServiceDefaultsExtensions
{
    public static IHostApplicationBuilder AddServiceDefaults(this IHostApplicationBuilder builder)
    {
        var seqUrl = builder.Configuration.GetConnectionString("Seq")
            ?? throw new InvalidOperationException("Missing ConnectionStrings:Seq");

        // Both services log to Seq, so one order can be followed across services by filtering on OrderId.
        builder.Services.AddSerilog(config => config
            .ReadFrom.Configuration(builder.Configuration)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Service", builder.Environment.ApplicationName)
            .WriteTo.Console()
            .WriteTo.Seq(seqUrl));

        return builder;
    }
}
