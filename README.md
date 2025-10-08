# MovieDataFetcher

A comprehensive movie data management application that fetches, processes, and stores movie information using The Movie Database (TMDB) API. Features asynchronous processing, real-time updates, and a modern Blazor UI.

## Features

- **Movie Search**: Search for movies by title using TMDB API
- **Detailed Movie Information**: Complete movie data including director, year, rating, overview, and poster images
- **Asynchronous Processing**: Background processing of movie metadata and poster images
- **Real-time Updates**: Live updates via Blazor Server with automatic polling
- **Database Storage**: Persistent storage using Entity Framework Core with SQL Server
- **Service Bus Integration**: Azure Service Bus for message-driven architecture (optional)
- **Modern UI**: Responsive Blazor Server interface with real-time data binding
- **Docker Support**: Full Docker Compose setup for easy deployment

## Architecture

```
┌─────────────────┐    ┌──────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   Blazor UI     │    │   Web API        │    │   Services      │    │   External API  │
│   (Server)      │◄──►│   (.NET 8)       │◄──►│   (Background)  │◄──►│   (TMDB API)    │
│                 │    │                  │    │                 │    │                 │
│ • Search UI     │    │ • Controllers    │    │ • Message       │    │ • Movie Data    │
│ • Movie Cards   │    │ • Real-time      │    │   Handlers      │    │ • Images        │
│ • Live Updates  │    │   Updates        │    │ • Processing    │    │ • Credits       │
└─────────────────┘    └──────────────────┘    └─────────────────┘    └─────────────────┘
                                │                        │
                                ▼                        ▼
                       ┌─────────────────┐    ┌─────────────────┐
                       │   Database      │    │   Service Bus   │
                       │   (SQL Server)  │    │   (Azure)       │
                       │                 │    │                 │
                       │ • Movies        │    │ • Metadata      │
                       │                 │    │   Queue         │
                       │                 │    │ • Poster        │
                       │                 │    │   Queue         │
                       └─────────────────┘    └─────────────────┘
```

## Technology Stack

- **Backend**: .NET 8 Web API with Blazor Server
- **Database**: SQL Server with Entity Framework Core
- **External API**: The Movie Database (TMDB) API
- **Messaging**: Azure Service Bus (optional, for advanced features)
- **Frontend**: Blazor Server with real-time updates
- **Architecture**: Clean Architecture with separation of concerns
- **Containerization**: Docker and Docker Compose

## Project Structure

```
MovieDataFetcher/
├── src/
│   ├── MovieDataFetcher.Infrastructure/     # Data layer
│   │   ├── Models/                          # Domain models
│   │   │   └── Movie.cs                     # Movie entity
│   │   ├── Repositories/                    # Data access
│   │   │   ├── IMovieRepository.cs          # Repository interface
│   │   │   └── MovieRepository.cs           # Movie repository implementation
│   │   ├── Migrations/                      # EF Core migrations
│   │   └── MovieDbContext.cs                # EF Core context
│   │
│   ├── MovieDataFetcher.Services/           # Business logic layer
│   │   ├── Interfaces/                      # Service contracts
│   │   │   └── IMovieDataService.cs         # Movie data service interface
│   │   ├── MessageHandlers/                 # Background services (optional)
│   │   │   ├── MovieMetadataHandler.cs      # Metadata processor
│   │   │   └── MoviePosterHandler.cs        # Poster processor
│   │   ├── Models/                          # Service models
│   │   │   ├── Models.cs                    # DTOs and view models
│   │   │   └── ServiceBusMessages.cs        # Message contracts
│   │   ├── TmdbApiService.cs                # TMDB API integration
│   │   └── MovieProcessingService.cs        # Processing orchestration
│   │
│   └── MovieDataFetcher.Web/                # Presentation layer
│       ├── Controllers/                     # API controllers
│       │   └── MoviesController.cs          # Movie API endpoints
│       ├── Components/                      # Blazor components
│       │   └── MovieSearch.razor            # Search interface
│       ├── Pages/                           # Blazor pages
│       │   ├── Index.razor                  # Home page
│       │   ├── _Host.cshtml                 # Host page
│       │   └── _Layout.cshtml               # Layout page
│       ├── Shared/                          # Shared components
│       │   └── MainLayout.razor             # Main layout
│       ├── Program.cs                       # Application startup
│       ├── appsettings.json                 # Configuration
│       └── Dockerfile                       # Docker configuration
│
├── docker-compose.yml                       # Docker services orchestration
├── MovieDataFetcher.sln                     # Solution file
└── README.md                                # This file
```

## Getting Started

### Prerequisites

- **For Docker Setup** (Recommended):
  - Docker Desktop installed and running
  - TMDB API Key (free from [TMDB](https://www.themoviedb.org/settings/api))

- **For Local Development**:
  - .NET 8 SDK
  - SQL Server (LocalDB or full instance)
  - TMDB API Key
  - Azure Service Bus (optional, for background processing features)

### Option 1: Quick Start with Docker (Recommended)

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd MovieDataFetcher
   ```

2. **Get your TMDB API Key**
   - Go to [The Movie Database (TMDB)](https://www.themoviedb.org/)
   - Create an account or sign in
   - Go to Settings > API
   - Request an API key (v3 auth)
   - Copy your API key

3. **Update docker-compose.yml**
   - Open `docker-compose.yml`
   - Replace `YOUR_TMDB_API_KEY_HERE` with your actual TMDB API key on line 42

4. **Start all services**
   ```bash
   docker-compose up -d
   ```

   This will start:
   - SQL Server (port 1433)
   - The web application (port 8080)
   
   Note: The database will be created and migrations will run automatically on first startup.

5. **Open your browser**
   - Navigate to `http://localhost:8080`
   - The Blazor interface will load automatically

6. **Stop services**
   ```bash
   docker-compose down
   ```

   To remove all data including the database:
   ```bash
   docker-compose down -v
   ```

### Option 2: Local Development Setup

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd MovieDataFetcher
   ```

2. **Configure API key**
   
   Edit `src/MovieDataFetcher.Web/appsettings.json` and update:
   ```json
   {
     "TmdbApi": {
       "ApiKey": "YOUR_TMDB_API_KEY_HERE",
       "BaseUrl": "https://api.themoviedb.org/3",
       "ImageBaseUrl": "https://image.tmdb.org/t/p"
     }
   }
   ```

3. **Configure database connection** (optional)
   
   By default, the app uses SQL Server LocalDB. To use a different SQL Server instance, update the connection string:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MovieDataFetcherDb;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

4. **Run database migrations**
   ```bash
   dotnet ef database update --project src/MovieDataFetcher.Infrastructure --startup-project src/MovieDataFetcher.Web
   ```

5. **Run the application**
   ```bash
   dotnet run --project src/MovieDataFetcher.Web
   ```

6. **Open your browser**
   - Navigate to `http://localhost:5036`
   - The Blazor interface will load automatically

### Option 3: Using Azure Service Bus (Advanced)

The application can optionally use Azure Service Bus for asynchronous message processing. This is not required for basic functionality.

1. **Create Azure Service Bus namespace**
   - Go to [Azure Portal](https://portal.azure.com/)
   - Create a Service Bus namespace
   - Get the connection string from the namespace

2. **Create queues**
   
   Create two queues in your Service Bus namespace:
   - `movie-metadata`
   - `movie-poster`

3. **Update configuration**
   
   Edit `src/MovieDataFetcher.Web/appsettings.json`:
   ```json
   {
     "ServiceBus": {
       "ConnectionString": "Endpoint=sb://yournamespace.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=yourkey",
       "MetadataQueueName": "movie-metadata",
       "PosterQueueName": "movie-poster"
     }
   }
   ```

## API Endpoints

The application exposes the following REST API endpoints:

- `GET /api/movies/search?query={title}&page={page}` - Search for movies by title
- `POST /api/movies/fetch` - Fetch and save a movie with full details
  - Request body: `{ "title": "Movie Name" }`
- `GET /api/movies` - Get all saved movies
- `GET /api/movies/{id}` - Get specific movie details
- `GET /api/movies/{id}/status` - Get movie processing status
- `POST /api/movies/{id}/process-metadata` - Manually trigger metadata processing (requires Service Bus)

## How It Works

1. **Search**: User enters a movie title in the Blazor interface
2. **API Call**: Backend calls TMDB API to search for movies
3. **Display**: Results are shown with movie posters and basic info
4. **Fetch**: User clicks "Get Movie Data" to fetch detailed information
5. **Data Retrieval**: Application fetches complete movie details including:
   - Director name (from crew credits)
   - Release year
   - Rating
   - Poster image URL
6. **Storage**: All data is persisted in SQL Server database
7. **Real-time Updates**: Blazor UI automatically refreshes to show saved movies

## Database Schema

The application uses a simplified single-table database design:

**Movies Table**:
- `Id` (int, Primary Key) - Auto-incrementing ID
- `Name` (nvarchar, unique) - Movie title
- `Poster` (nvarchar, nullable) - URL to movie poster image
- `Director` (nvarchar, nullable) - Movie director name
- `Year` (int, nullable) - Release year
- `Rating` (decimal, nullable) - Movie rating (0-10 scale)
- `CreatedAt` (datetime2) - Record creation timestamp
- `UpdatedAt` (datetime2) - Record last update timestamp

## Docker Configuration Details

### Services

The `docker-compose.yml` defines the following services:

1. **sqlserver**: SQL Server 2022 Express edition
   - Accessible on port 1433
   - Data persisted in Docker volume `sqlserver_data`

2. **movie-fetcher-web**: The .NET web application
   - Accessible on port 8080 (HTTP)
   - Automatically runs database migrations on startup
   - Connects to SQL Server container
   - Configured via environment variables

### Environment Variables

The Docker setup uses environment variables to configure the application:

- `ConnectionStrings__DefaultConnection`: SQL Server connection string
- `TmdbApi__ApiKey`: Your TMDB API key

### Data Persistence

Database data is stored in a Docker volume named `sqlserver_data`. This means your movie data will persist even if you stop and restart the containers. To completely reset:

```bash
docker-compose down -v  # Removes volumes
docker-compose up -d    # Fresh start
```

## Troubleshooting

### Docker Issues

**Problem**: `docker-compose up` fails
- Ensure Docker Desktop is running
- Check that ports 1433 and 8080 are not in use
- Try `docker-compose down -v` to clean up, then `docker-compose up -d`

**Problem**: Can't connect to SQL Server
- Wait 30-60 seconds for SQL Server to fully start
- Check logs: `docker-compose logs sqlserver`

**Problem**: Migrations don't run
- Check web application logs: `docker-compose logs movie-fetcher-web`
- Manually run: `docker-compose exec movie-fetcher-web dotnet ef database update`

### Application Issues

**Problem**: Search returns no results
- Verify your TMDB API key is correct
- Check the application logs for API errors

**Problem**: Movies not saving
- Check database connection in logs
- Verify database migrations have run successfully

## Development

### Running Tests

```bash
dotnet test
```

### Code Formatting

The project follows standard .NET coding conventions. Use Visual Studio's built-in formatter:
- Format document: `Ctrl+K, Ctrl+D`
- Format selection: `Ctrl+K, Ctrl+F`

### Adding New Features

The application follows Clean Architecture principles:
- **Domain models**: `src/MovieDataFetcher.Infrastructure/Models/`
- **Business logic**: `src/MovieDataFetcher.Services/`
- **API endpoints**: `src/MovieDataFetcher.Web/Controllers/`
- **UI components**: `src/MovieDataFetcher.Web/Components/`

## Performance Features

- **Asynchronous Processing**: Non-blocking background operations
- **Database Optimization**: Proper indexing and query optimization
- **Connection Pooling**: Efficient database connection management
- **HTTP Client Reuse**: Shared HttpClient instances for external API calls

## Security Considerations

- **API Key Management**: Store TMDB API key in configuration (use User Secrets for local development)
- **Input Validation**: Proper validation of user inputs
- **SQL Injection Prevention**: Parameterized queries with EF Core
- **HTTPS Support**: Configured for secure communication

## License

This project is provided as-is for educational and demonstration purposes.

## Acknowledgments

- Movie data provided by [The Movie Database (TMDB)](https://www.themoviedb.org/)
- This product uses the TMDB API but is not endorsed or certified by TMDB
