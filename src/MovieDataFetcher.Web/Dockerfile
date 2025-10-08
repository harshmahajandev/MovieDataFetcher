# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY ["src/MovieDataFetcher.Web/MovieDataFetcher.Web.csproj", "MovieDataFetcher.Web/"]
COPY ["src/MovieDataFetcher.Services/MovieDataFetcher.Services.csproj", "MovieDataFetcher.Services/"]
COPY ["src/MovieDataFetcher.Infrastructure/MovieDataFetcher.Infrastructure.csproj", "MovieDataFetcher.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "MovieDataFetcher.Web/MovieDataFetcher.Web.csproj"

# Copy source code
COPY src/ .

# Build the application
WORKDIR "/src/MovieDataFetcher.Web"
RUN dotnet build "MovieDataFetcher.Web.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "MovieDataFetcher.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Install EF Core tools for migrations
RUN dotnet tool install --global dotnet-ef --version 8.0.0
ENV PATH="$PATH:/root/.dotnet/tools"

# Final stage - using SDK image to have dotnet-ef available
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS final
WORKDIR /app

# Copy published app
COPY --from=publish /app/publish .

# Copy source projects for running migrations
COPY --from=build /src /app/src

# Copy dotnet-ef tool from publish stage
COPY --from=publish /root/.dotnet/tools /root/.dotnet/tools
ENV PATH="$PATH:/root/.dotnet/tools"

# Copy entrypoint script
COPY src/MovieDataFetcher.Web/entrypoint.sh /app/entrypoint.sh
RUN chmod +x /app/entrypoint.sh

EXPOSE 8080

ENTRYPOINT ["/app/entrypoint.sh"]
