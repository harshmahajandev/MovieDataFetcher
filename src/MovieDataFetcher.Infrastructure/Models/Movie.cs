using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MovieDataFetcher.Infrastructure.Models;

    public class Movie
    {
        public int Id { get; set; }
        
        [StringLength(500)]
        public string? Poster { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string? Director { get; set; }
        
        public int? Year { get; set; }
        
        [Range(0, 10)]
        public decimal? Rating { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

public class MovieSearchResult
{
    public List<Movie> Results { get; set; } = new();
    public int TotalResults { get; set; }
    public int Page { get; set; }
    public int TotalPages { get; set; }
}
