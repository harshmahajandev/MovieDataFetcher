FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/MovieDataFetcher.Web/MovieDataFetcher.Web.csproj", "src/MovieDataFetcher.Web/"]
COPY ["src/MovieDataFetcher.Core/MovieDataFetcher.Core.csproj", "src/MovieDataFetcher.Core/"]
COPY ["src/MovieDataFetcher.Services/MovieDataFetcher.Services.csproj", "src/MovieDataFetcher.Services/"]
COPY ["src/MovieDataFetcher.Infrastructure/MovieDataFetcher.Infrastructure.csproj", "src/MovieDataFetcher.Infrastructure/"]
RUN dotnet restore "src/MovieDataFetcher.Web/MovieDataFetcher.Web.csproj"
COPY . .
WORKDIR "/src/src/MovieDataFetcher.Web"
RUN dotnet build "MovieDataFetcher.Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MovieDataFetcher.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MovieDataFetcher.Web.dll"]
