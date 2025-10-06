namespace MovieDataFetcher.Services.Models;

public class Movie
{
    public int Id { get; set; }
    public int TmdbId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Director { get; set; }
    public int? Year { get; set; }
    public decimal? Rating { get; set; }
    public string? Overview { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public decimal? Popularity { get; set; }
    public int? VoteCount { get; set; }
    public string? PosterPath { get; set; }
    public byte[]? PosterImage { get; set; }
    public string? BackdropPath { get; set; }
    public string? OriginalLanguage { get; set; }
    public string? OriginalTitle { get; set; }
    public bool Adult { get; set; }
    public bool Video { get; set; }
    public List<int> GenreIds { get; set; } = new();
    public List<Genre> Genres { get; set; } = new();
    public List<Actor> Cast { get; set; } = new();
    public List<CrewMember> Crew { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class Genre
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<Movie> Movies { get; set; } = new();
}

public class Actor
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Character { get; set; }
    public int? Order { get; set; }
    public string? ProfilePath { get; set; }
    public List<Movie> Movies { get; set; } = new();
}

public class CrewMember
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Job { get; set; }
    public string? Department { get; set; }
    public string? ProfilePath { get; set; }
    public List<Movie> Movies { get; set; } = new();
}

public class MovieSearchResult
{
    public List<Movie> Results { get; set; } = new();
    public int Page { get; set; }
    public int TotalPages { get; set; }
    public int TotalResults { get; set; }
}
