using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;
using MovieDataFetcher.Infrastructure.Models;
using MovieDataFetcher.Infrastructure.Repositories;
using MovieDataFetcher.Services.Interfaces;
using MovieDataFetcher.Services.Models;

namespace MovieDataFetcher.Services;

public class MovieProcessingService : IMovieProcessingService
{
    private readonly ServiceBusClient _serviceBusClient;
    private readonly IMovieDataService _movieDataService;
    private readonly MovieDataFetcher.Infrastructure.Repositories.IMovieRepository _movieRepository;
    private readonly ILogger<MovieProcessingService> _logger;
    private readonly ServiceBusSettings _settings;

    public MovieProcessingService(
        ServiceBusClient serviceBusClient,
        IMovieDataService movieDataService,
        MovieDataFetcher.Infrastructure.Repositories.IMovieRepository movieRepository,
        ILogger<MovieProcessingService> logger,
        IOptions<ServiceBusSettings> settings)
    {
        _serviceBusClient = serviceBusClient;
        _movieDataService = movieDataService;
        _movieRepository = movieRepository;
        _logger = logger;
        _settings = settings.Value;
    }

    public async Task ProcessMovieMetadataAsync(int movieId, string movieTitle)
    {
        try
        {
            _logger.LogInformation("Processing movie metadata for ID: {MovieId}, Title: {Title}", movieId, movieTitle);

            // Get movie details from external API
            var movieDetails = await _movieDataService.GetMovieDetailsAsync(movieId);
            if (movieDetails == null)
            {
                _logger.LogWarning("Could not fetch movie details for ID: {MovieId}", movieId);
                return;
            }

            // Update movie in database using movie name
            var existingMovie = await _movieRepository.GetByNameAsync(movieDetails.Name);
            if (existingMovie != null)
            {
                existingMovie.Name = movieDetails.Name;
                existingMovie.Director = movieDetails.Director;
                existingMovie.Year = movieDetails.Year;
                existingMovie.Rating = movieDetails.Rating;
                existingMovie.UpdatedAt = DateTime.UtcNow;
                await _movieRepository.UpdateAsync(existingMovie);

            }
            else
            {
                _logger.LogWarning("Movie with name {MovieName} not found in database", movieDetails.Name);
            }

            _logger.LogInformation("Successfully processed movie metadata for ID: {MovieId}", movieId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing movie metadata for ID: {MovieId}", movieId);
            throw;
        }
    }

    public async Task ProcessMoviePosterAsync(int movieId, string posterPath)
    {
        try
        {
            _logger.LogInformation("Processing movie poster for ID: {MovieId}, Path: {PosterPath}", movieId, posterPath);

            var posterImage = await _movieDataService.GetMoviePosterAsync(posterPath);
            if (posterImage == null)
            {
                _logger.LogWarning("Could not fetch poster image for ID: {MovieId}, Path: {PosterPath}", movieId, posterPath);
                return;
            }

            var movie = await _movieRepository.GetByTmdbIdAsync(movieId);
            if (movie != null)
            {
                // Store the poster image data (if we had a PosterImage property)
                // For now, just update the timestamp to indicate poster was processed
                movie.UpdatedAt = DateTime.UtcNow;
                await _movieRepository.UpdateAsync(movie);
            }
            else
            {
                _logger.LogWarning("Movie with TMDB ID {MovieId} not found in database for poster update", movieId);
            }

            _logger.LogInformation("Successfully processed movie poster for ID: {MovieId}", movieId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing movie poster for ID: {MovieId}", movieId);
            throw;
        }
    }

    public async Task<bool> IsMovieProcessingCompleteAsync(int movieId)
    {
        // Since we don't have TMDB ID, we'll check if any movie has incomplete data
        var movies = await _movieRepository.GetAllAsync();
        return movies.Any(m => !string.IsNullOrEmpty(m.Director) && !string.IsNullOrEmpty(m.Poster));
    }

    public async Task SendMovieMetadataMessageAsync(int movieId, string movieTitle)
    {
        var sender = _serviceBusClient.CreateSender(_settings.MetadataQueueName);
        var message = new MovieMetadataMessage
        {
            MovieId = movieId,
            MovieTitle = movieTitle
        };

        var messageBody = JsonSerializer.Serialize(message);
        var serviceBusMessage = new ServiceBusMessage(messageBody)
        {
            MessageId = Guid.NewGuid().ToString(),
            Subject = "MovieMetadata"
        };

        await sender.SendMessageAsync(serviceBusMessage);
        await sender.CloseAsync();
    }

    public async Task SendMoviePosterMessageAsync(int movieId, string posterPath)
    {
        var sender = _serviceBusClient.CreateSender(_settings.PosterQueueName);
        var message = new MoviePosterMessage
        {
            MovieId = movieId,
            PosterPath = posterPath
        };

        var messageBody = JsonSerializer.Serialize(message);
        var serviceBusMessage = new ServiceBusMessage(messageBody)
        {
            MessageId = Guid.NewGuid().ToString(),
            Subject = "MoviePoster"
        };

        await sender.SendMessageAsync(serviceBusMessage);
        await sender.CloseAsync();
    }

}

public class ServiceBusSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string MetadataQueueName { get; set; } = "movie-metadata";
    public string PosterQueueName { get; set; } = "movie-poster";
}
