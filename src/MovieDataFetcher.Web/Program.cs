using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using MovieDataFetcher.Infrastructure;
using MovieDataFetcher.Infrastructure.Repositories;
using MovieDataFetcher.Services;
using MovieDataFetcher.Services.MessageHandlers;
using MovieDataFetcher.Services.Interfaces;
using Polly;
using Polly.Extensions.Http;
using MovieDataFetcher.Services.Models;

namespace MovieDataFetcher.Web;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // Add Entity Framework
        builder.Services.AddDbContext<MovieDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        // Add repositories
        builder.Services.AddScoped<MovieDataFetcher.Infrastructure.Repositories.IMovieRepository, MovieRepository>();

            // Add external services
            builder.Services.AddHttpClient<IMovieDataService, TmdbApiService>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(60);
                client.DefaultRequestHeaders.Add("User-Agent", "MovieDataFetcher/1.0");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler()
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true,
                SslProtocols = System.Security.Authentication.SslProtocols.Tls12 | System.Security.Authentication.SslProtocols.Tls13
            })
            .AddPolicyHandler(GetRetryPolicy());
            builder.Services.Configure<TmdbApiSettings>(builder.Configuration.GetSection("TmdbApi"));

        // Add processing service
        builder.Services.AddScoped<IMovieProcessingService, MovieProcessingService>();

        // Add Service Bus
        builder.Services.AddSingleton<ServiceBusClient>(provider =>
        {
            var connectionString = builder.Configuration.GetConnectionString("ServiceBus");
            return new ServiceBusClient(connectionString);
        });
        builder.Services.Configure<ServiceBusSettings>(builder.Configuration.GetSection("ServiceBus"));

        // Add message handlers
        builder.Services.AddHostedService<MovieMetadataHandler>();
        builder.Services.AddHostedService<MoviePosterHandler>();

        // Add Blazor Server
        builder.Services.AddRazorPages();
        builder.Services.AddServerSideBlazor();

        // Configure HttpClient for Blazor components
        builder.Services.AddHttpClient("MovieDataFetcher", client =>
        {
            // This will be set to the current request's base address when used in Blazor components
        });

        var app = builder.Build();

        // Configure the HTTP request pipeline
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();

        app.UseAuthorization();

        app.MapControllers();
        app.MapBlazorHub();
        app.MapFallbackToPage("/_Host");

        // Ensure database is created
        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<MovieDbContext>();
            context.Database.EnsureCreated();
        }

        app.Run();
    }

    static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .OrResult(msg => !msg.IsSuccessStatusCode)
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    Console.WriteLine($"Retry {retryCount} after {timespan} seconds");
                });
    }
}
