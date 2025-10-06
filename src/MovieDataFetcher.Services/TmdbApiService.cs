using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Globalization;
using MovieDataFetcher.Services.Interfaces;
using MovieDataFetcher.Infrastructure.Models;

namespace MovieDataFetcher.Services;

public class TmdbApiService : IMovieDataService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<TmdbApiService> _logger;
    private readonly TmdbApiSettings _settings;
    private readonly JsonSerializerOptions _jsonOptions;

    public TmdbApiService(HttpClient httpClient, ILogger<TmdbApiService> logger, IOptions<TmdbApiSettings> settings)
    {
        _httpClient = httpClient;
        _logger = logger;
        _settings = settings.Value;

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            Converters = { new JsonStringEnumConverter(), new DateTimeConverter() }
        };
    }

    public async Task<MovieSearchResult> SearchMoviesAsync(string query, int page = 1)
    {
        try
        {
            var url = $"{_settings.BaseUrl}/search/movie?api_key={_settings.ApiKey}&query={Uri.EscapeDataString(query)}&page={page}";
            var response = await _httpClient.GetStringAsync(url);

            TmdbSearchResponse? searchResult;
            try
            {
                searchResult = JsonSerializer.Deserialize<TmdbSearchResponse>(response, _jsonOptions);
            }
            catch (JsonException jsonEx)
            {
                _logger.LogError(jsonEx, "Failed to deserialize search response for query: {Query}", query);
                // Return empty result instead of throwing
                return new MovieSearchResult
                {
                    Results = new List<Movie>(),
                    Page = 1,
                    TotalPages = 0,
                    TotalResults = 0
                };
            }

            return new MovieSearchResult
            {
                Results = searchResult?.Results?.Select(MapToMovie).ToList() ?? new List<Movie>(),
                Page = searchResult?.Page ?? 1,
                TotalPages = searchResult?.TotalPages ?? 0,
                TotalResults = searchResult?.TotalResults ?? 0
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching movies for query: {Query}", query);
            throw;
        }
    }

        public async Task<TmdbSearchResponse?> SearchMoviesRawAsync(string query, int page = 1)
    {
        try
        {
            var url = $"{_settings.BaseUrl}/search/movie?api_key={_settings.ApiKey}&query={Uri.EscapeDataString(query)}&page={page}";
            var response = await _httpClient.GetStringAsync(url);

            TmdbSearchResponse? searchResult;
            try
            {
                searchResult = JsonSerializer.Deserialize<TmdbSearchResponse>(response, _jsonOptions);
            }
            catch (JsonException jsonEx)
            {
                _logger.LogError(jsonEx, "Failed to deserialize search response for query: {Query}", query);
                return null;
            }

            return searchResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching movies for query: {Query}", query);
            return null;
        }
    }

    public async Task<Movie?> GetMovieDetailsAsync(int movieId)
        {
            try
            {
                var url = $"{_settings.BaseUrl}/movie/{movieId}?api_key={_settings.ApiKey}&append_to_response=credits";
                var response = await _httpClient.GetStringAsync(url);

                TmdbMovieDetails? movieDetails;
                try
                {
                    movieDetails = JsonSerializer.Deserialize<TmdbMovieDetails>(response, _jsonOptions);
                }
                catch (JsonException jsonEx)
                {
                    _logger.LogError(jsonEx, "Failed to deserialize movie details for ID: {MovieId}", movieId);
                    return null;
                }

                if (movieDetails != null)
                {
                    var movie = MapToMovieDetails(movieDetails);
                    _logger.LogInformation("Extracted director '{Director}' for movie '{MovieName}' (ID: {MovieId})", 
                        movie.Director, movie.Name, movieId);
                    return movie;
                }
                
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting movie details for ID: {MovieId}", movieId);
                return null;
            }
        }

    public async Task<byte[]?> GetMoviePosterAsync(string posterPath)
    {
        try
        {
            if (string.IsNullOrEmpty(posterPath))
                return null;

            var url = $"{_settings.ImageBaseUrl}/w500{posterPath}";
            var response = await _httpClient.GetByteArrayAsync(url);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting movie poster for path: {PosterPath}", posterPath);
            return null;
        }
    }





    private Movie MapToMovie(TmdbMovieResult result)
    {
        return new Movie
        {
            Name = result.Title,
            Year = result.ReleaseDate?.Year,
            Rating = result.VoteAverage,
            Poster = result.PosterPath != null ? $"{_settings.ImageBaseUrl}/w500{result.PosterPath}" : null
        };
    }

    private Movie MapToMovieDetails(TmdbMovieDetails details)
    {
        var movie = new Movie
        {
            Name = details.Title,
            Year = details.ReleaseDate?.Year,
            Rating = details.VoteAverage,
            Poster = details.PosterPath != null ? $"{_settings.ImageBaseUrl}/w500{details.PosterPath}" : null
        };

        // Find director from crew
        var director = details.Credits?.Crew?.FirstOrDefault(c => c.Job?.Equals("Director", StringComparison.OrdinalIgnoreCase) == true);
        if (director != null)
        {
            movie.Director = director.Name;
        }

        return movie;
    }
}

public class TmdbApiSettings
{
    public string ApiKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://api.themoviedb.org/3";
    public string ImageBaseUrl { get; set; } = "https://image.tmdb.org/t/p";
}

// TMDB API Response Models
public class TmdbSearchResponse
{
    [JsonPropertyName("page")]
    public int Page { get; set; }

    [JsonPropertyName("results")]
    public List<TmdbMovieResult> Results { get; set; } = new();

    [JsonPropertyName("total_pages")]
    public int TotalPages { get; set; }

    [JsonPropertyName("total_results")]
    public int TotalResults { get; set; }
}

public class TmdbMovieResult
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("overview")]
    public string Overview { get; set; } = string.Empty;

    [JsonPropertyName("release_date")]
    public DateTime? ReleaseDate { get; set; }

    [JsonPropertyName("popularity")]
    public decimal Popularity { get; set; }

    [JsonPropertyName("vote_average")]
    public decimal VoteAverage { get; set; }

    [JsonPropertyName("vote_count")]
    public int VoteCount { get; set; }

    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; set; }

    [JsonPropertyName("backdrop_path")]
    public string? BackdropPath { get; set; }

    [JsonPropertyName("original_language")]
    public string? OriginalLanguage { get; set; }

    [JsonPropertyName("original_title")]
    public string? OriginalTitle { get; set; }

    [JsonPropertyName("adult")]
    public bool Adult { get; set; }

    [JsonPropertyName("video")]
    public bool Video { get; set; }

    [JsonPropertyName("genre_ids")]
    public List<int> GenreIds { get; set; } = new();
}

public class TmdbMovieDetails
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("overview")]
    public string Overview { get; set; } = string.Empty;

    [JsonPropertyName("release_date")]
    public DateTime? ReleaseDate { get; set; }

    [JsonPropertyName("popularity")]
    public decimal Popularity { get; set; }

    [JsonPropertyName("vote_average")]
    public decimal VoteAverage { get; set; }

    [JsonPropertyName("vote_count")]
    public int VoteCount { get; set; }

    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; set; }

    [JsonPropertyName("backdrop_path")]
    public string? BackdropPath { get; set; }

    [JsonPropertyName("original_language")]
    public string? OriginalLanguage { get; set; }

    [JsonPropertyName("original_title")]
    public string? OriginalTitle { get; set; }

    [JsonPropertyName("adult")]
    public bool Adult { get; set; }

    [JsonPropertyName("video")]
    public bool Video { get; set; }

    [JsonPropertyName("genre_ids")]
    public List<int>? GenreIds { get; set; }

    [JsonPropertyName("credits")]
    public TmdbCredits? Credits { get; set; }
}

public class TmdbCredits
{
    [JsonPropertyName("crew")]
    public List<TmdbCrewMember> Crew { get; set; } = new();
}

public class TmdbCrewMember
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("job")]
    public string? Job { get; set; }

    [JsonPropertyName("department")]
    public string? Department { get; set; }

    [JsonPropertyName("profile_path")]
    public string? ProfilePath { get; set; }
}

public class DateTimeConverter : JsonConverter<DateTime?>
{
    public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        if (reader.TokenType == JsonTokenType.String)
        {
            var dateString = reader.GetString();

            if (string.IsNullOrEmpty(dateString))
            {
                return null;
            }

            // Try parsing with common date formats
            if (DateTime.TryParseExact(dateString, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                return date;
            }

            if (DateTime.TryParseExact(dateString, "yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                return date;
            }

            if (DateTime.TryParseExact(dateString, "yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                return date;
            }

            // If all else fails, try standard parsing
            if (DateTime.TryParse(dateString, out date))
            {
                return date;
            }

            // If parsing fails completely, return null instead of throwing
            return null;
        }

        throw new JsonException($"Unable to convert \"{reader.GetString()}\" to DateTime?.");
    }

    public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
    {
        if (value.HasValue)
        {
            writer.WriteStringValue(value.Value.ToString("yyyy-MM-dd"));
        }
        else
        {
            writer.WriteNullValue();
        }
    }
}
