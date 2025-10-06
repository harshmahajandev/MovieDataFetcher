using MovieDataFetcher.Infrastructure.Models;
using MovieDataFetcher.Services;

namespace MovieDataFetcher.Services.Interfaces;

    public interface IMovieDataService
    {
        Task<MovieSearchResult> SearchMoviesAsync(string query, int page = 1);
        Task<TmdbSearchResponse?> SearchMoviesRawAsync(string query, int page = 1);
        Task<Movie?> GetMovieDetailsAsync(int movieId);
        Task<byte[]?> GetMoviePosterAsync(string posterPath);
    }

public interface IMovieProcessingService
{
    Task ProcessMovieMetadataAsync(int movieId, string movieTitle);
    Task ProcessMoviePosterAsync(int movieId, string posterPath);
    Task<bool> IsMovieProcessingCompleteAsync(int movieId);
    Task SendMovieMetadataMessageAsync(int movieId, string movieTitle);
    Task SendMoviePosterMessageAsync(int movieId, string posterPath);
}

