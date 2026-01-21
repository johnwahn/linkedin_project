using Azure.Identity;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text.Json.Serialization;
using Azure.Core;
using Microsoft.Extensions.Configuration;
using Integrations.Middleware;
using Microsoft.Azure.Functions.Worker.Extensions.OpenApi.Extensions;
using Microsoft.Extensions.Logging;
using Azure.Security.KeyVault.Secrets;
using TenantConfigurationManagement.Services;
using TenantConfigurationManagement.Data;
using TenantConfigurationManagement.Interfaces;
using TenantConfigurationManagement.Repositories;
using RedisCache;
using Google;
using Integrations.CustomerSystems;
using ClaudeAi;
using Integrations.Services;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices((context, services) =>
    {
        //Add logging
        services.AddLogging(loggingBuilder =>
        {
            loggingBuilder.AddConfiguration(context.Configuration.GetSection("Logging"));
            loggingBuilder.AddConsole();
            loggingBuilder.AddApplicationInsights();

            loggingBuilder.AddFilter("System.Net.Http.HttpClient", LogLevel.Warning);
            loggingBuilder.AddFilter("System.Net.Http.HttpClient.InforCSD", LogLevel.Warning);
        });
        var serviceProvider = services.BuildServiceProvider();
        var loggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>();

        // Create Logger for application
        var logger = loggerFactory.CreateLogger<Program>();
        logger.LogInformation("Azure Functions application starting. Ready to receive requests.");


        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();
        services.AddControllers()
            .AddJsonOptions(opts => opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        var configuration = context.Configuration;

        logger.LogInformation("Database connection string configured successfully.");

        var keyVaultUrl = context.Configuration["KeyVaultUrl"] ?? Environment.GetEnvironmentVariable("KEY_VAULT_URL");

        if (string.IsNullOrEmpty(keyVaultUrl))
        {
            throw new InvalidOperationException("Key Vault URL is not configured");
        }

        services.AddSingleton(sp => new SecretClient(
            new Uri(keyVaultUrl),
            new DefaultAzureCredential())
        );

        services.AddSingleton(serviceProvider =>
        {
            var secretClient = serviceProvider.GetRequiredService<SecretClient>();
            var host = Environment.GetEnvironmentVariable("POSTGRES_HOST");
            var database = Environment.GetEnvironmentVariable("POSTGRES_DB");
            var port = Environment.GetEnvironmentVariable("POSTGRES_PORT") ?? "5432";
            var environmentUsername = Environment.GetEnvironmentVariable("POSTGRES_USER");
            var environmentPassword = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD");

            // Retrieve username and password from Key Vault
            var username = secretClient.GetSecret(environmentUsername).Value.Value;
            var password = secretClient.GetSecret(environmentPassword).Value.Value;

            var connectionString = $"Host={host};Database={database};Username={username};Password={password};Port={port};SSL Mode=Require;Trust Server Certificate=true;";

            return new TenantConfigContext(connectionString);
        });

        services.AddSingleton<TokenCredential>(new DefaultAzureCredential(
            new DefaultAzureCredentialOptions
            {
                ExcludeSharedTokenCacheCredential = true
            })
        );

        services.AddSingleton<RequestHandler>();

        services.AddHttpClient(Common.Utilities.Constants.HttpClientNames.GoogleApi);
        services.AddSingleton<IGoogleAPI, GoogleAPI>();

        services.AddHttpClient(Common.Utilities.Constants.HttpClientNames.AnthropicClient);
        services.AddSingleton<IAnthropic, AnthropicClient>();

        services.AddSingleton(typeof(IRepository<>), typeof(BaseRepository<>));

        services.AddSingleton(typeof(SystemConfigService<>));

        services.AddCustomerSystems();

        services.AddSingleton<ICacheService, CacheService>();
        services.AddHostedService(sp => (CacheService)sp.GetRequiredService<ICacheService>());

        //TODO - This needs to be converted to a factory in the future
        services.AddSingleton<Salesforce>();

        services.AddSingleton<IRedisService>(sp =>
        {
            var logger = sp.GetRequiredService<ILogger<RedisService>>();
            var secretClient = sp.GetRequiredService<SecretClient>();
            var connectionStringKey = Environment.GetEnvironmentVariable("REDIS_CONNECTION_STRING");

            var connectionString = secretClient.GetSecret(connectionStringKey).Value.Value;

            return new RedisService(connectionString, logger);
        });

        Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
    })
    .ConfigureOpenApi()
    .Build();

host.Run();