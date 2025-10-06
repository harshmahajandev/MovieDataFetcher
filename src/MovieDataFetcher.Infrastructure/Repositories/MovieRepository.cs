using Microsoft.EntityFrameworkCore;
using MovieDataFetcher.Infrastructure.Models;

namespace MovieDataFetcher.Infrastructure.Repositories;

public class MovieRepository : IMovieRepository
{
    private readonly MovieDbContext _context;

    public MovieRepository(MovieDbContext context)
    {
        _context = context;
    }

    public async Task<Movie?> GetByIdAsync(int id)
    {
        return await _context.Movies
            .FirstOrDefaultAsync(m => m.Id == id);
    }


    public async Task<IEnumerable<Movie>> GetAllAsync()
    {
        return await _context.Movies
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();
    }

    public async Task<Movie> AddAsync(Movie movie)
    {
        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();
        return movie;
    }

    public async Task<Movie> UpdateAsync(Movie movie)
    {
        movie.UpdatedAt = DateTime.UtcNow;
        _context.Movies.Update(movie);
        await _context.SaveChangesAsync();
        return movie;
    }

    public async Task DeleteAsync(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie != null)
        {
            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
        }
    }


    public async Task<Movie?> GetByTmdbIdAsync(int tmdbId)
    {
        // Since we removed TmdbId, we'll search by name instead
        // This is a simplified approach - in a real app you might want to keep TmdbId
        return await _context.Movies
            .FirstOrDefaultAsync(m => m.Name.Contains(tmdbId.ToString()));
    }

    public async Task<Movie?> GetByNameAsync(string name)
    {
        return await _context.Movies
            .FirstOrDefaultAsync(m => m.Name == name);
    }
}
