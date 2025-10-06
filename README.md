# MovieDataFetcher

A comprehensive movie data management application that fetches, processes, and stores movie information using The Movie Database (TMDB) API. Features asynchronous processing, real-time updates, and a modern Blazor UI.

## Features

- **Movie Search**: Search for movies by title using TMDB API
- **Detailed Movie Information**: Complete movie data including director, year, rating, overview, and poster images
- **Asynchronous Processing**: Background processing of movie metadata and poster images
- **Real-time Updates**: Live updates via Blazor Server with automatic polling
- **Database Storage**: Persistent storage using Entity Framework Core with SQL Server
- **Service Bus Integration**: Azure Service Bus for message-driven architecture
- **Modern UI**: Responsive Blazor Server interface with real-time data binding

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
                       │ • Genres        │    │   Queue         │
                       │ • Actors        │    │ • Poster        │
                       │ • Crew          │    │   Queue         │
                       └─────────────────┘    └─────────────────┘
```

## Technology Stack

- **Backend**: .NET 8 Web API with Blazor Server
- **Database**: SQL Server with Entity Framework Core
- **External API**: The Movie Database (TMDB) API
- **Messaging**: Azure Service Bus (with local emulator)
- **Frontend**: Blazor Server with real-time updates
- **Architecture**: Clean Architecture with separation of concerns

## Project Structure

```
MovieDataFetcher/
├── src/
│   ├── MovieDataFetcher.Infrastructure/     # Data layer
│   │   ├── Models/                          # Domain models
│   │   │   ├── Movie.cs                     # Movie entity
│   │   │   ├── Genre.cs                     # Genre entity
│   │   │   ├── Actor.cs                     # Actor entity
│   │   │   └── MovieProcessingStatus.cs     # Processing status
│   │   ├── Repositories/                    # Data access
│   │   │   └── MovieRepository.cs           # Movie repository
│   │   └── MovieDbContext.cs                # EF Core context
│   │
│   ├── MovieDataFetcher.Services/           # Business logic layer
│   │   ├── Interfaces/                      # Service contracts
│   │   │   └── IMovieDataService.cs         # Movie data service interface
│   │   ├── MessageHandlers/                 # Background services
│   │   │   ├── MovieMetadataHandler.cs      # Metadata processor
│   │   │   └── MoviePosterHandler.cs        # Poster processor
│   │   ├── Models/                          # Service models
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
│       │   └── _Host.cshtml                 # Host page
│       └── Program.cs                       # Application startup
│
├── docker-compose.yml                       # Docker services
├── MovieDataFetcher.sln                     # Solution file
└── README.md                                # This file
```

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server (LocalDB or full instance)
- Docker Desktop (for Service Bus emulator)
- TMDB API Key (get free key from [TMDB](https://www.themoviedb.org/settings/api))

### Quick Start with Docker

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd MovieDataFetcher
   ```

2. **Start infrastructure services**
   ```bash
   docker-compose up -d
   ```

3. **Configure API key**
   - Update `src/MovieDataFetcher.Web/appsettings.json`
   - Add your TMDB API key to `TmdbApi:ApiKey`

4. **Run the application**
   ```bash
   dotnet run --project src/MovieDataFetcher.Web
   ```

5. **Open your browser**
   - Navigate to `http://localhost:5036`
   - The Blazor interface will load automatically

### Manual Setup (without Docker)

1. **Install SQL Server LocalDB**
   - Install SQL Server Express LocalDB
   - Update connection string in `appsettings.json`

2. **Install Azure Service Bus Emulator**
   - Install Azure Service Bus Emulator
   - Update Service Bus connection string

3. **Run the application**
   ```bash
   dotnet run --project src/MovieDataFetcher.Web
   ```

## API Endpoints

- `GET /api/movies/search?query={title}&page={page}` - Search for movies
- `POST /api/movies/fetch` - Fetch and save a movie with full details
- `GET /api/movies` - Get all saved movies
- `GET /api/movies/{id}` - Get specific movie details
- `GET /api/movies/{id}/status` - Get movie processing status
- `POST /api/movies/{id}/process-metadata` - Manually trigger metadata processing

## How It Works

1. **Search**: User enters a movie title in the Blazor interface
2. **API Call**: Backend calls TMDB API to search for movies
3. **Display**: Results are shown with movie posters and basic info
4. **Fetch**: User clicks "Get Movie Data" to fetch detailed information
5. **Async Processing**: Movie details are processed asynchronously:
   - Metadata (director, year, rating, overview) is fetched and stored
   - Poster images are downloaded and processed
   - Service Bus messages coordinate the processing
6. **Real-time Updates**: Blazor UI automatically updates as processing completes
7. **Database Storage**: All data is persisted in SQL Server database

## Key Features

### Asynchronous Processing
- **Message-Driven Architecture**: Uses Azure Service Bus for decoupled processing
- **Background Services**: Metadata and poster processing happen in background
- **Real-time Updates**: UI updates automatically as processing completes

### Data Management
- **Complete Movie Data**: Director, year, rating, overview, poster images
- **Relational Database**: Proper entity relationships with EF Core
- **Data Integrity**: Foreign key constraints and data validation

### Modern UI
- **Blazor Server**: Real-time updates without page refreshes
- **Responsive Design**: Works on desktop and mobile devices
- **Live Polling**: Automatically refreshes data every 5 seconds

## Key Components

### TmdbApiService
- Handles all TMDB API interactions
- Maps external API responses to internal models
- Fetches movie details including director information
- Downloads poster images

### MovieProcessingService
- Orchestrates asynchronous movie processing
- Manages Service Bus message sending
- Coordinates metadata and poster processing

### Message Handlers
- **MovieMetadataHandler**: Processes movie metadata in background
- **MoviePosterHandler**: Handles poster image processing
- **Background Services**: Run continuously to process messages

### MovieRepository
- Data access layer with Entity Framework Core
- Implements repository pattern for clean separation
- Handles complex queries with includes for related data

### Blazor Components
- **MovieSearch.razor**: Main search interface with real-time updates
- **Live Polling**: Automatically refreshes data every 5 seconds
- **Responsive Design**: Modern CSS with grid layout

## Database Schema

The application uses a simplified single-table database design:

- **Movies**: Core movie information with the following columns:
  - `Id` (Primary Key)
  - `Poster` (URL to movie poster image)
  - `Name` (Movie title)
  - `Director` (Movie director)
  - `Year` (Release year)
  - `Rating` (Movie rating out of 10)
  - `CreatedAt` (Record creation timestamp)
  - `UpdatedAt` (Record last update timestamp)

## Recent Improvements

### ✅ Database Schema Simplification (Latest)
- Simplified to single Movie table with 5 core columns
- Removed complex relational tables (Genres, Actors, CrewMembers)
- Updated all services and UI to work with simplified schema
- Applied database migration to update schema
- Added unique constraint on movie names to prevent duplicates

### ✅ TMDB API Integration Fixes
- Fixed SSL connection issues with TMDB API
- Implemented custom HttpClient configuration with certificate validation bypass
- Added retry logic with exponential backoff for failed API calls
- Created raw search API to preserve TMDB IDs for detailed movie information

### ✅ Code Cleanup
- Removed unused methods and dead code
- Eliminated stub/placeholder methods
- Fixed async method warnings
- Improved code maintainability
- Added comprehensive logging for debugging

### ✅ Director Information (Completed)
- TMDB ID extraction is working correctly
- API calls to TMDB are successful
- Director information is being fetched and displayed for both new and existing movies
- Automatic director fetching for existing movies with missing director information
- Successfully extracting director names from TMDB crew data

## Performance Features

- **Asynchronous Processing**: Non-blocking background operations
- **Database Optimization**: Proper indexing and query optimization
- **Caching**: In-memory caching for frequently accessed data
- **Connection Pooling**: Efficient database connection management

## Error Handling

- **Comprehensive Logging**: Structured logging throughout the application
- **Graceful Degradation**: Handles API failures gracefully
- **Retry Logic**: Automatic retry for transient failures
- **User Feedback**: Clear error messages in the UI

## Security Considerations

- **API Key Management**: Secure storage of TMDB API key
- **Input Validation**: Proper validation of user inputs
- **SQL Injection Prevention**: Parameterized queries with EF Core
- **HTTPS Support**: Secure communication (when configured)

## Monitoring and Observability

- **Structured Logging**: Detailed logs for debugging and monitoring
- **Health Checks**: Built-in health check endpoints
- **Performance Metrics**: Request timing and processing metrics
- **Error Tracking**: Comprehensive error logging and tracking

This project demonstrates enterprise-level architecture patterns and is suitable for production use with proper configuration and deployment.