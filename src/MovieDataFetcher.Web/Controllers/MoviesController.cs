using Microsoft.AspNetCore.Mvc;
using MovieDataFetcher.Services.Interfaces;
using MovieDataFetcher.Infrastructure.Models;
using MovieDataFetcher.Infrastructure.Repositories;

namespace MovieDataFetcher.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly IMovieDataService _movieDataService;
    private readonly MovieDataFetcher.Infrastructure.Repositories.IMovieRepository _movieRepository;
    private readonly IMovieProcessingService _processingService;
    private readonly ILogger<MoviesController> _logger;

    public MoviesController(
        IMovieDataService movieDataService,
        MovieDataFetcher.Infrastructure.Repositories.IMovieRepository movieRepository,
        IMovieProcessingService processingService,
        ILogger<MoviesController> logger)
    {
        _movieDataService = movieDataService;
        _movieRepository = movieRepository;
        _processingService = processingService;
        _logger = logger;
    }

    [HttpGet("search")]
    public async Task<ActionResult<MovieSearchResult>> SearchMovies([FromQuery] string query, [FromQuery] int page = 1)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("Query parameter is required");
            }

            var result = await _movieDataService.SearchMoviesAsync(query, page);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching movies for query: {Query}", query);
            return StatusCode(500, "An error occurred while searching movies");
        }
    }

        [HttpPost("fetch")]
        public async Task<ActionResult<Movie>> FetchMovie([FromBody] FetchMovieRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Title))
                {
                    return BadRequest("Title is required");
                }

                // Search for the movie first using raw search to get TMDB ID
                var rawSearchResult = await _movieDataService.SearchMoviesRawAsync(request.Title, 1);
                if (rawSearchResult?.Results == null || !rawSearchResult.Results.Any())
                {
                    return NotFound($"Movie '{request.Title}' not found");
                }

                var firstResult = rawSearchResult.Results.First();
                var tmdbId = firstResult.Id;
                _logger.LogInformation("Search returned {Count} results. First result: {MovieName} (TMDB ID: {TmdbId})", 
                    rawSearchResult.Results.Count, firstResult.Title, tmdbId);

                // Check if movie already exists in database by name
                var existingMovie = await _movieRepository.GetByNameAsync(firstResult.Title);
                if (existingMovie != null)
                {
                    _logger.LogInformation("Movie '{MovieName}' already exists in database with ID {Id}", firstResult.Title, existingMovie.Id);
                    
                    // If director is missing, try to fetch it
                    if (string.IsNullOrEmpty(existingMovie.Director))
                    {
                        _logger.LogInformation("Director missing for existing movie '{MovieName}', fetching details...", firstResult.Title);
                        var existingMovieDetails = await _movieDataService.GetMovieDetailsAsync(tmdbId);
                        if (existingMovieDetails != null && !string.IsNullOrEmpty(existingMovieDetails.Director))
                        {
                            existingMovie.Director = existingMovieDetails.Director;
                            existingMovie.UpdatedAt = DateTime.UtcNow;
                            await _movieRepository.UpdateAsync(existingMovie);
                            _logger.LogInformation("Updated director for '{MovieName}' to '{Director}'", firstResult.Title, existingMovieDetails.Director);
                        }
                    }
                    
                    return Ok(existingMovie);
                }
                
                var movieDetails = await _movieDataService.GetMovieDetailsAsync(tmdbId);
                if (movieDetails == null)
                {
                    _logger.LogWarning("Could not fetch detailed information for movie '{MovieName}' (TMDB ID: {TmdbId})", firstResult.Title, tmdbId);
                    // Fall back to basic search result
                    movieDetails = new Movie
                    {
                        Name = firstResult.Title,
                        Year = firstResult.ReleaseDate?.Year,
                        Rating = firstResult.VoteAverage,
                        Poster = firstResult.PosterPath != null ? $"https://image.tmdb.org/t/p/w500{firstResult.PosterPath}" : null
                    };
                }

                // Create a new movie record with detailed info
                var newMovie = new Movie
                {
                    Name = movieDetails.Name,
                    Poster = movieDetails.Poster,
                    Year = movieDetails.Year,
                    Rating = movieDetails.Rating,
                    Director = movieDetails.Director,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await _movieRepository.AddAsync(newMovie);
                _logger.LogInformation("Added new movie '{MovieName}' with director '{Director}' to database with ID {Id}", 
                    newMovie.Name, newMovie.Director, newMovie.Id);

                return Ok(newMovie);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching movie: {Title}", request.Title);
                return StatusCode(500, "An error occurred while fetching the movie");
            }
        }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Movie>>> GetMovies()
    {
        try
        {
            var movies = await _movieRepository.GetAllAsync();
            return Ok(movies);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting movies");
            return StatusCode(500, "An error occurred while getting movies");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Movie>> GetMovie(int id)
    {
        try
        {
            var movie = await _movieRepository.GetByIdAsync(id);
            if (movie == null)
            {
                return NotFound();
            }

            return Ok(movie);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting movie with ID: {Id}", id);
            return StatusCode(500, "An error occurred while getting the movie");
        }
    }

    [HttpGet("{id}/status")]
    public async Task<ActionResult<MovieStatusResponse>> GetMovieStatus(int id)
    {
        try
        {
            var movie = await _movieRepository.GetByIdAsync(id);
            if (movie == null)
            {
                return NotFound();
            }

            var isComplete = await _processingService.IsMovieProcessingCompleteAsync(0); // Simplified

            return Ok(new MovieStatusResponse
            {
                MovieId = id,
                Title = movie.Name,
                Director = movie.Director,
                Year = movie.Year,
                Rating = movie.Rating,
                HasPoster = !string.IsNullOrEmpty(movie.Poster),
                IsComplete = isComplete
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting movie status for ID: {Id}", id);
            return StatusCode(500, "An error occurred while getting movie status");
        }
    }

    [HttpPost("{id}/process-metadata")]
    public async Task<ActionResult> ProcessMetadata(int id)
    {
        try
        {
            var movie = await _movieRepository.GetByIdAsync(id);
            if (movie == null)
            {
                return NotFound();
            }

            // Manually trigger metadata processing for testing
            await _processingService.ProcessMovieMetadataAsync(0, movie.Name);
            
            return Ok(new { message = "Metadata processing triggered" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing metadata for ID: {Id}", id);
            return StatusCode(500, "An error occurred while processing metadata");
        }
    }
}

public class FetchMovieRequest
{
    public string Title { get; set; } = string.Empty;
}

public class MovieStatusResponse
{
    public int MovieId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Director { get; set; }
    public int? Year { get; set; }
    public decimal? Rating { get; set; }
    public bool HasPoster { get; set; }
    public bool IsComplete { get; set; }
}
