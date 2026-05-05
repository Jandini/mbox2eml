using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.CommandLine;
using System.Reflection;
using Serilog;
internal static class Extensions
{
    internal static void LogVersion<T>(this IServiceProvider provider) => provider
        .GetRequiredService<ILogger<T>>()
        .LogInformation($"mbox2eml {Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion}");

    internal static CancellationTokenSource GetCancellationTokenSource(this IServiceProvider provider)
    {
        var cancellationTokenSource = new CancellationTokenSource();

        Console.CancelKeyPress += (sender, eventArgs) =>
        {
            if (!cancellationTokenSource.IsCancellationRequested)
            {
                provider.GetRequiredService<ILogger<Program>>()
                    .LogWarning("User break (Ctrl+C) detected. Shutting down gracefully...");

                cancellationTokenSource.Cancel();
                eventArgs.Cancel = true;
            }
        };

        return cancellationTokenSource;
    }

    internal static IConfigurationBuilder AddApplicationSettings(this IConfigurationBuilder builder)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
        var basePath = AppContext.BaseDirectory;

        return builder
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true);
    }

    internal static IServiceCollection AddConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        return services
            .Configure<ProgramOptions>(configuration.GetSection("mbox2eml"))
            .AddSingleton(configuration);            
    }

    internal static IServiceCollection AddLogging(this IServiceCollection services, IConfiguration configuration)
    {
        var loggerConfiguration = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.Console()
            .ReadFrom.Configuration(configuration);

        return services.AddLogging(builder => builder
            .AddSerilog(loggerConfiguration.CreateLogger(), dispose: true));
    }

    internal static IServiceCollection AddServices(this IServiceCollection services)
    {
        return services
            .AddSingleton(sp => sp.GetRequiredService<IOptions<ProgramOptions>>().Value)
            .AddSingleton<IMboxMessageSplitter, MboxMessageSplitter>()
            .AddSingleton<IEmlWriter, FileSystemEmlWriter>()
            .AddSingleton<IMailboxConverter, MailboxConverter>()
            .AddSingleton(static sp => ConvertCommand.Create(sp))
            .AddTransient<Main>();
    }
}
