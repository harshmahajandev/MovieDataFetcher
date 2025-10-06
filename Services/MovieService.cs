using SimpleMovieApp.Models;
using System.Text.Json;

namespace SimpleMovieApp.Services;

public class MovieService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly List<Movie> _movies = new();

    public MovieService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<MovieSearchResult> SearchMoviesAsync(string query)
    {
        try
        {
            var apiKey = _configuration["TmdbApi:ApiKey"];
            var baseUrl = _configuration["TmdbApi:BaseUrl"];
            
            var url = $"{baseUrl}/search/movie?api_key={apiKey}&query={Uri.EscapeDataString(query)}";
            
            var response = await _httpClient.GetStringAsync(url);
            var tmdbResponse = JsonSerializer.Deserialize<TmdbSearchResponse>(response);

            var movies = tmdbResponse?.Results?.Select(MapToMovie).ToList() ?? new List<Movie>();

            return new MovieSearchResult
            {
                Results = movies,
                TotalResults = tmdbResponse?.TotalResults ?? 0
            };
        }
        catch (Exception)
        {
            return new MovieSearchResult();
        }
    }

    public async Task<Movie?> GetMovieDetailsAsync(int tmdbId)
    {
        try
        {
            var apiKey = _configuration["TmdbApi:ApiKey"];
            var baseUrl = _configuration["TmdbApi:BaseUrl"];
            
            var url = $"{baseUrl}/movie/{tmdbId}?api_key={apiKey}";
            
            var response = await _httpClient.GetStringAsync(url);
            var tmdbMovie = JsonSerializer.Deserialize<TmdbMovieDetails>(response);

            if (tmdbMovie != null)
            {
                return MapToMovieDetails(tmdbMovie);
            }
        }
        catch (Exception)
        {
            // Return null on error
        }

        return null;
    }

    public async Task<Movie> SaveMovieAsync(Movie movie)
    {
        movie.Id = _movies.Count + 1;
        movie.CreatedAt = DateTime.UtcNow;
        _movies.Add(movie);
        return movie;
    }

    public List<Movie> GetAllMovies()
    {
        return _movies.ToList();
    }

    private Movie MapToMovie(TmdbMovieResult result)
    {
        return new Movie
        {
            Title = result.Title,
            Year = result.ReleaseDate?.Year,
            Overview = result.Overview,
            PosterUrl = !string.IsNullOrEmpty(result.PosterPath) 
                ? $"https://image.tmdb.org/t/p/w500{result.PosterPath}" 
                : null
        };
    }

    private Movie MapToMovieDetails(TmdbMovieDetails details)
    {
        return new Movie
        {
            Title = details.Title,
            Director = details.Credits?.Crew?.FirstOrDefault(c => c.Job == "Director")?.Name,
            Year = details.ReleaseDate?.Year,
            Rating = details.VoteAverage,
            Overview = details.Overview,
            PosterUrl = !string.IsNullOrEmpty(details.PosterPath) 
                ? $"https://image.tmdb.org/t/p/w500{details.PosterPath}" 
                : null
        };
    }
}

// TMDB API Response Models
public class TmdbSearchResponse
{
    public List<TmdbMovieResult> Results { get; set; } = new();
    public int TotalResults { get; set; }
}

public class TmdbMovieResult
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Overview { get; set; }
    public string? PosterPath { get; set; }
    public DateTime? ReleaseDate { get; set; }
}

public class TmdbMovieDetails
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Overview { get; set; }
    public string? PosterPath { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public decimal VoteAverage { get; set; }
    public TmdbCredits? Credits { get; set; }
}

public class TmdbCredits
{
    public List<TmdbCrewMember> Crew { get; set; } = new();
}

public class TmdbCrewMember
{
    public string Name { get; set; } = string.Empty;
    public string Job { get; set; } = string.Empty;
}