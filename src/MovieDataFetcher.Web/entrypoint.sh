#!/bin/bash
set -e

echo "Starting application entrypoint..."

# Wait for SQL Server to be ready
echo "Waiting for SQL Server to be ready..."
sleep 15

# Run database migrations
echo "Running database migrations..."
cd /app
dotnet ef database update --project src/MovieDataFetcher.Infrastructure/MovieDataFetcher.Infrastructure.csproj --startup-project src/MovieDataFetcher.Web/MovieDataFetcher.Web.csproj --verbose || echo "Migration failed or already up to date"

# Start the application
echo "Starting application..."
exec dotnet MovieDataFetcher.Web.dll

