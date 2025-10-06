using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MovieDataFetcher.Infrastructure.Models;
using MovieDataFetcher.Services.Models;
using MovieDataFetcher.Services.Interfaces;
using System.Text.Json;

namespace MovieDataFetcher.Services.MessageHandlers;

public class MovieMetadataHandler : BackgroundService
{
    private readonly ServiceBusClient _serviceBusClient;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<MovieMetadataHandler> _logger;
    private readonly ServiceBusSettings _settings;

    public MovieMetadataHandler(
        ServiceBusClient serviceBusClient,
        IServiceProvider serviceProvider,
        ILogger<MovieMetadataHandler> logger,
        IOptions<ServiceBusSettings> settings)
    {
        _serviceBusClient = serviceBusClient;
        _serviceProvider = serviceProvider;
        _logger = logger;
        _settings = settings.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Starting MovieMetadataHandler for queue: {QueueName}", _settings.MetadataQueueName);

        var processor = _serviceBusClient.CreateProcessor(_settings.MetadataQueueName, new ServiceBusProcessorOptions
        {
            MaxConcurrentCalls = 1,
            AutoCompleteMessages = false
        });

        processor.ProcessMessageAsync += ProcessMessageAsync;
        processor.ProcessErrorAsync += ProcessErrorAsync;

        await processor.StartProcessingAsync(stoppingToken);
        _logger.LogInformation("MovieMetadataHandler started successfully");

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        finally
        {
            _logger.LogInformation("Stopping MovieMetadataHandler");
            await processor.StopProcessingAsync(stoppingToken);
        }
    }

    private async Task ProcessMessageAsync(ProcessMessageEventArgs args)
    {
        try
        {
            var messageBody = args.Message.Body.ToString();
            _logger.LogInformation("Received metadata message: {MessageBody}", messageBody);

            var metadataMessage = JsonSerializer.Deserialize<MovieMetadataMessage>(messageBody);

            if (metadataMessage != null)
            {
                _logger.LogInformation("Processing metadata for MovieId: {MovieId}, Title: {Title}", metadataMessage.MovieId, metadataMessage.MovieTitle);

                using var scope = _serviceProvider.CreateScope();
                var processingService = scope.ServiceProvider.GetRequiredService<IMovieProcessingService>();

                await processingService.ProcessMovieMetadataAsync(metadataMessage.MovieId, metadataMessage.MovieTitle);
                _logger.LogInformation("Successfully processed metadata for MovieId: {MovieId}", metadataMessage.MovieId);
            }
            else
            {
                _logger.LogWarning("Failed to deserialize metadata message: {MessageBody}", messageBody);
            }

            await args.CompleteMessageAsync(args.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing movie metadata message");
            await args.AbandonMessageAsync(args.Message);
        }
    }

    private Task ProcessErrorAsync(ProcessErrorEventArgs args)
    {
        _logger.LogError(args.Exception, "Error in movie metadata message processor");
        return Task.CompletedTask;
    }
}
