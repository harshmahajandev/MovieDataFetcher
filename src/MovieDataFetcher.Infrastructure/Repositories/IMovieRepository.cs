using MovieDataFetcher.Infrastructure.Models;

namespace MovieDataFetcher.Infrastructure.Repositories;

public interface IMovieRepository
{
    Task<Movie?> GetByIdAsync(int id);
    Task<Movie?> GetByTmdbIdAsync(int tmdbId);
    Task<Movie?> GetByNameAsync(string name);
    Task<IEnumerable<Movie>> GetAllAsync();
    Task<Movie> AddAsync(Movie movie);
    Task<Movie> UpdateAsync(Movie movie);
    Task DeleteAsync(int id);
}

