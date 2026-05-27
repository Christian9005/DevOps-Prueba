using DevOps.Microservice.Api.Security;

namespace DevOps.Microservice.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDevOpsApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton(serviceProvider =>
            CreateSecurityOptions(serviceProvider.GetRequiredService<IConfiguration>()));
        services.AddReplayProtectionCache(configuration);
        services.AddSingleton<JwtValidator>();
        services.AddSingleton<ReplayProtectionStore>();

        return services;
    }

    private static DevOpsSecurityOptions CreateSecurityOptions(IConfiguration configuration)
    {
        var apiKey = configuration["API_KEY"];
        var jwtSecret = configuration["JWT_SECRET"];
        var missingSettings = new List<string>();

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            missingSettings.Add("API_KEY");
        }

        if (string.IsNullOrWhiteSpace(jwtSecret))
        {
            missingSettings.Add("JWT_SECRET");
        }

        if (missingSettings.Count > 0)
        {
            throw new InvalidOperationException(
                $"Missing required configuration: {string.Join(", ", missingSettings)}.");
        }

        return new DevOpsSecurityOptions(apiKey!, jwtSecret!);
    }

    private static IServiceCollection AddReplayProtectionCache(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var redisUrl = configuration["REDIS_URL"];
        if (string.IsNullOrWhiteSpace(redisUrl))
        {
            services.AddDistributedMemoryCache();
            return services;
        }

        services.AddStackExchangeRedisCache(options => options.Configuration = redisUrl);
        return services;
    }
}
