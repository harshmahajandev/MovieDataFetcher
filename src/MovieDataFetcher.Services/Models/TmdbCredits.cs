using System.Text.Json.Serialization;

namespace MovieDataFetcher.Services.Models;

public class TmdbCredits
{
    [JsonPropertyName("crew")]
    public List<TmdbCrewMember> Crew { get; set; } = new();
}

