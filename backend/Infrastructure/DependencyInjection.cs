using DressMe.BackgroundWorkers;
using DressMe.Services.Ai;
using DressMe.Services.Interfaces;
using DressMe.Services.Notifications;
using DressMe.Services.Recommendations;
using DressMe.Services.Wardrobe;
using DressMe.Services.Weather;
using FirebaseAdmin;
using Google.Api.Gax.Grpc.Rest;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

namespace DressMe.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddNotificationServices(this IServiceCollection services, IConfiguration config)
    {
        var credentialsPath = config["Firebase:CredentialsPath"];
        var fullPath = !string.IsNullOrWhiteSpace(credentialsPath)
            ? Path.GetFullPath(credentialsPath, AppContext.BaseDirectory)
            : null;

        if (FirebaseApp.DefaultInstance is null && fullPath is not null && File.Exists(fullPath))
        {
            FirebaseApp.Create(new AppOptions
            {
                Credential = GoogleCredential.FromFile(fullPath)
            });
        }

        services.AddScoped<INotificationService, FcmNotificationService>();
        services.AddHostedService<DailyScheduleWorker>();
        return services;
    }

    public static IServiceCollection AddAiServices(this IServiceCollection services, IConfiguration config)
    {
        var endpoint = config["Ollama:Endpoint"] ?? "http://localhost:11434/v1";
        var apiKey = config["Ollama:ApiKey"] ?? "ollama";
        var model = config["Ollama:VisionModel"] ?? "qwen2.5vl:7b";

        services.AddSingleton(_ =>
        {
            var options = new OpenAIClientOptions
            {
                Endpoint = new Uri(endpoint)
            };
            var client = new OpenAIClient(new ApiKeyCredential(apiKey), options);
            return client.GetChatClient(model);
        });

        services.AddScoped<IAiVisionService, OllamaAiService>();
        return services;
    }

    public static IServiceCollection AddWeatherServices(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddHttpClient<IWeatherService, OpenMeteoService>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(5);
        });

        return services;
    }

    public static IServiceCollection AddWardrobeServices(this IServiceCollection services, IConfiguration config)
    {
        var projectId = config["Firebase:ProjectId"]
            ?? throw new InvalidOperationException("Не задан Firebase:ProjectId.");
        var credentialsPath = config["Firebase:CredentialsPath"];
        var fullPath = !string.IsNullOrWhiteSpace(credentialsPath)
            ? Path.GetFullPath(credentialsPath, AppContext.BaseDirectory)
            : null;

        services.AddSingleton(_ =>
        {
            var builder = new FirestoreDbBuilder
            {
                ProjectId = projectId,
                GrpcAdapter = RestGrpcAdapter.Default
            };

            if (fullPath is not null && File.Exists(fullPath))
            {
                builder.CredentialsPath = fullPath;
            }

            return builder.Build();
        });

        services.AddScoped<IExifService, ExifMetadataService>();
        services.AddScoped<IWardrobeService, FirestoreWardrobeService>();
        return services;
    }

    public static IServiceCollection AddRecommendationServices(this IServiceCollection services)
    {
        services.AddScoped<IOutfitService, OutfitRecommendationService>();
        services.AddScoped<ISeasonService, SeasonDetectorService>();
        return services;
    }


}
