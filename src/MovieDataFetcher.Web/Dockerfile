FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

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

FROM build AS publish
RUN dotnet publish "MovieDataFetcher.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Install EF Core tools for migrations
RUN dotnet tool install --global dotnet-ef
ENV PATH="$PATH:/root/.dotnet/tools"

FROM base AS final
WORKDIR /app

# Install EF Core tools in the final image
USER root
RUN apt-get update && apt-get install -y wget
RUN wget -q https://packages.microsoft.com/config/debian/11/packages-microsoft-prod.deb
RUN dpkg -i packages-microsoft-prod.deb
RUN apt-get update && apt-get install -y dotnet-sdk-8.0
RUN dotnet tool install --global dotnet-ef
ENV PATH="$PATH:/root/.dotnet/tools"

# Copy published app
COPY --from=publish /app/publish .

# Copy migration projects for running migrations
COPY --from=build /src/MovieDataFetcher.Infrastructure /app/MovieDataFetcher.Infrastructure
COPY --from=build /src/MovieDataFetcher.Web /app/MovieDataFetcher.Web

# Create and copy entrypoint script
COPY src/MovieDataFetcher.Web/entrypoint.sh /app/entrypoint.sh
RUN chmod +x /app/entrypoint.sh

ENTRYPOINT ["/app/entrypoint.sh"]
