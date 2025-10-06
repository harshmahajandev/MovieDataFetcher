using Microsoft.EntityFrameworkCore;
using MovieDataFetcher.Infrastructure.Models;

namespace MovieDataFetcher.Infrastructure;

public class MovieDbContext : DbContext
{
    public MovieDbContext(DbContextOptions<MovieDbContext> options) : base(options)
    {
    }

    public DbSet<Movie> Movies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

            // Movie configuration
            modelBuilder.Entity<Movie>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Director).HasMaxLength(100);
                entity.Property(e => e.Poster).HasMaxLength(500);
                entity.Property(e => e.Rating).HasPrecision(18, 4);
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.UpdatedAt).IsRequired();
                
                // Add unique constraint on Name to prevent duplicates
                entity.HasIndex(e => e.Name).IsUnique();
            });
    }
}
