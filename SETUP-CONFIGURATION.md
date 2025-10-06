# Configuration Setup

## Required API Keys

### 1. TMDB API Key
1. Go to [The Movie Database (TMDB)](https://www.themoviedb.org/)
2. Create an account or sign in
3. Go to Settings > API
4. Request an API key (v3 auth)
5. Copy your API key

### 2. Azure Service Bus (Optional)
If you want to use the message queue functionality:
1. Go to [Azure Portal](https://portal.azure.com/)
2. Create a Service Bus namespace
3. Get the connection string from the namespace
4. Create queues named `movie-metadata` and `movie-poster`

## Configuration Steps

1. Copy `src/MovieDataFetcher.Web/appsettings.template.json` to `src/MovieDataFetcher.Web/appsettings.json`
2. Replace the placeholder values:
   - `YOUR_TMDB_API_KEY_HERE` with your actual TMDB API key
   - `YOUR_AZURE_SERVICEBUS_CONNECTION_STRING_HERE` with your Azure Service Bus connection string (if using Service Bus)

## Example Configuration

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MovieDataFetcherDb;Trusted_Connection=true;MultipleActiveResultSets=true",
    "ServiceBus": "Endpoint=sb://yournamespace.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=yourkey"
  },
  "TmdbApi": {
    "ApiKey": "your_actual_tmdb_api_key_here",
    "BaseUrl": "https://api.themoviedb.org/3",
    "ImageBaseUrl": "https://image.tmdb.org/t/p"
  },
  "ServiceBus": {
    "ConnectionString": "Endpoint=sb://yournamespace.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=yourkey",
    "MetadataQueueName": "movie-metadata",
    "PosterQueueName": "movie-poster"
  }
}
```

## Running the Application

1. Update the configuration as described above
2. Run `dotnet restore` to restore packages
3. Run `dotnet ef database update -p src/MovieDataFetcher.Infrastructure -s src/MovieDataFetcher.Web` to create the database
4. Run `dotnet run --project src/MovieDataFetcher.Web` to start the application
5. Navigate to `http://localhost:5036` in your browser

## Features

- ✅ Movie search and fetching from TMDB API
- ✅ Director information extraction from movie credits
- ✅ Duplicate prevention with unique constraints
- ✅ Real-time UI updates with Blazor
- ✅ RESTful API endpoints
- ✅ Entity Framework Core with SQL Server LocalDB
- ✅ Azure Service Bus integration (optional)
- ✅ Comprehensive logging and error handling
