namespace MovieDataFetcher.Services.Models;

public class ServiceBusSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string MetadataQueueName { get; set; } = "movie-metadata";
    public string PosterQueueName { get; set; } = "movie-poster";
}

