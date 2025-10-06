using Microsoft.AspNetCore.Mvc;
using SimpleMovieApp.Models;
using SimpleMovieApp.Services;

namespace SimpleMovieApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly MovieService _movieService;
    private readonly ILogger<MoviesController> _logger;

    public MoviesController(MovieService movieService, ILogger<MoviesController> logger)
    {
        _movieService = movieService;
        _logger = logger;
    }

    [HttpGet("search")]
    public async Task<ActionResult<MovieSearchResult>> SearchMovies([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return BadRequest("Query parameter is required");
        }

        try
        {
            var result = await _movieService.SearchMoviesAsync(query);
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
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest("Title is required");
        }

        try
        {
            // Search for the movie first
            var searchResult = await _movieService.SearchMoviesAsync(request.Title);
            var movie = searchResult.Results.FirstOrDefault();

            if (movie == null)
            {
                return NotFound($"Movie '{request.Title}' not found");
            }

            // Get detailed information
            var detailedMovie = await _movieService.GetMovieDetailsAsync(movie.Id);
            if (detailedMovie != null)
            {
                movie = detailedMovie;
            }

            // Save to local storage
            var savedMovie = await _movieService.SaveMovieAsync(movie);
            return Ok(savedMovie);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching movie: {Title}", request.Title);
            return StatusCode(500, "An error occurred while fetching the movie");
        }
    }

    [HttpGet]
    public ActionResult<List<Movie>> GetMovies()
    {
        try
        {
            var movies = _movieService.GetAllMovies();
            return Ok(movies);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting movies");
            return StatusCode(500, "An error occurred while getting movies");
        }
    }
}

public class FetchMovieRequest
{
    public string Title { get; set; } = string.Empty;
}