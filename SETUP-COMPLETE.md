# ✅ Setup Complete - Movie Data Fetcher

## 🎉 **All Services Running in Docker!**

Your complete Docker environment is now configured with all three services running in containers.

---

## 📊 **Current Status**

### ✅ **Running Services:**

| Service | Container | Port | Purpose |
|---------|-----------|------|---------|
| **SQL Server 2022** | movie-fetcher-sqlserver | 1433 | Application database |
| **Service Bus Emulator** | movie-fetcher-servicebus | 5672 | Message queues |
| **Web API** | movie-fetcher-web | 8080 | ASP.NET Core application |

### ✅ **Service Bus Queues Created:**

1. **`movie-metadata`** 
   - Max Delivery Count: 3
   - Lock Duration: 1 minute
   - Message TTL: 1 hour

2. **`movie-poster`**
   - Max Delivery Count: 3
   - Lock Duration: 1 minute
   - Message TTL: 1 hour

---

## 🔌 **Connection Details**

### SQL Server
```
Server: localhost,1433
Database: MovieDataFetcherDb
Username: sa
Password: YourStrong@Passw0rd
```

### Service Bus
```
Connection String: Endpoint=sb://localhost;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;
Namespace: sbemulatorns
Queues: movie-metadata, movie-poster
```

**Note:** Already configured in `appsettings.Development.json` ✅

---

## 🚀 **How to Run Your Application**

### Start All Services in Docker
```powershell
# Build and start all containers (SQL Server, Service Bus, Web API)
docker compose up -d

# Or build first, then start
docker compose build
docker compose up -d
```

### Access Your Application
- **Web API**: http://localhost:8080
- **Swagger/API Docs**: http://localhost:8080/swagger (if configured)

All services run in Docker containers and communicate via the internal network.

---

## 🐳 **Managing Docker Services**

### Start All Services
```powershell
docker compose up -d
```

### Stop All Services
```powershell
docker compose down
```

### View Logs
```powershell
# All services
docker compose logs -f

# Specific service
docker logs movie-fetcher-web
docker logs movie-fetcher-sqlserver
docker logs movie-fetcher-servicebus

# Follow logs for web app
docker logs -f movie-fetcher-web
```

### Check Status
```powershell
docker compose ps
# or
docker ps
```

### Restart Services
```powershell
# Restart all
docker compose restart

# Restart specific service
docker compose restart movie-fetcher-web
```

### Rebuild After Code Changes
```powershell
docker compose build movie-fetcher-web
docker compose up -d
```

---

## 📝 **Queue Configuration**

The queues are defined in `servicebus-config.json`:

```json
{
  "UserConfig": {
    "Logging": {
      "Type": "Console"
    },
    "Namespaces": [
      {
        "Name": "sbemulatorns",
        "Queues": [
          {
            "Name": "movie-metadata"
          },
          {
            "Name": "movie-poster"
          }
        ]
      }
    ]
  }
}
```

**Important Notes:**
- Namespace MUST be `"sbemulatorns"` (hardcoded in emulator)
- Max Message TTL is 1 hour (emulator limitation)
- Queues auto-created on startup

---

## 🧪 **Testing the Setup**

### 1. Test SQL Server Connection
```powershell
docker exec -it movie-fetcher-sqlserver /opt/mssql/bin/sqlcmd -S localhost -U sa -P "YourStrong@Passw0rd"
```

Then run:
```sql
USE MovieDataFetcherDb;
SELECT * FROM Movies;
GO
```

### 2. Test Service Bus Queues
Your application can now:
- Send messages to `movie-metadata` queue
- Send messages to `movie-poster` queue
- Process messages from these queues

### 3. Test Application
```powershell
# Run your application
dotnet run --project src/MovieDataFetcher.Web

# Then test movie search (example)
Invoke-WebRequest http://localhost:5000/api/movies/search?query=Inception
```

---

## 💾 **Data Persistence**

Your data is stored in Docker volumes:
- **SQL Server data:** `moviedatafetcher_sqlserver_data`
- **Service Bus data:** Stored in SQL Server databases

**Data survives container restarts!** ✅

To remove all data:
```powershell
docker compose -f docker-compose-lightweight.yml down -v
```

---

## 🔧 **Troubleshooting**

### Service Bus Won't Start
```powershell
# Check if SQL Server is running first
docker ps | Select-String "sqlserver"

# Restart in correct order
docker compose -f docker-compose-lightweight.yml down
docker compose -f docker-compose-lightweight.yml up -d sqlserver
Start-Sleep -Seconds 30
docker compose -f docker-compose-lightweight.yml up -d servicebus-emulator
```

### SQL Server Connection Issues
```powershell
# Check SQL Server logs
docker logs movie-fetcher-sqlserver --tail 50

# Restart SQL Server
docker restart movie-fetcher-sqlserver
```

### Queue Not Found
- Make sure namespace is `sbemulatorns` in your connection string
- Queue names: `movie-metadata` and `movie-poster`
- Restart Service Bus if needed

---

## 💡 **Development Workflow**

### Daily Workflow
1. **Start all Docker services:**
   ```powershell
   docker compose up -d
   ```

2. **Make code changes** to your application

3. **Rebuild and restart the web app:**
   ```powershell
   docker compose build movie-fetcher-web
   docker compose up -d
   ```

4. **View logs to debug:**
   ```powershell
   docker logs -f movie-fetcher-web
   ```

5. **Stop when done** (optional):
   ```powershell
   docker compose down
   ```

### After Code Changes
```powershell
# Quick rebuild and restart
docker compose up -d --build movie-fetcher-web
```

### After Database Changes
Migrations run automatically when the web container starts (via `entrypoint.sh`).

To run manually:
```powershell
docker exec -it movie-fetcher-web dotnet ef database update --project /app/src/MovieDataFetcher.Infrastructure/MovieDataFetcher.Infrastructure.csproj --startup-project /app/src/MovieDataFetcher.Web/MovieDataFetcher.Web.csproj
```

---

## 📊 **Resource Usage**

Current setup uses:
- **Disk:** ~1.5 GB (much less than full Docker setup)
- **RAM:** ~2 GB
- **Free Disk Space:** 6.16 GB ✅

This lightweight setup is perfect for your current disk space!

---

## 🎯 **What's Next?**

You're now ready to:
1. ✅ Start developing your application
2. ✅ Search movies via TMDB API
3. ✅ Store data in SQL Server
4. ✅ Send/receive messages via Service Bus queues
5. ✅ Process movie metadata asynchronously

---

## 📚 **Additional Documentation**

- `CURRENT-STATUS.md` - Current environment status
- `DOCKER.md` - Complete Docker guide
- `DOCKER-QUICKSTART.md` - Quick command reference
- `docker-compose-lightweight.yml` - Docker configuration
- `servicebus-config.json` - Queue configuration

---

## ✨ **Summary**

| Component | Status |
|-----------|--------|
| SQL Server Container | ✅ Running (localhost:1433) |
| Service Bus Container | ✅ Running (localhost:5672) |
| Web API Container | ✅ Running (localhost:8080) |
| Queues | ✅ Created (movie-metadata, movie-poster) |
| Database | ✅ Created with migrations |
| Auto Migrations | ✅ Enabled via entrypoint.sh |
| Ready to Use | ✅ YES! |

---

## 🚀 **Quick Start Commands**

```powershell
# Start everything
docker compose up -d

# View logs
docker compose logs -f

# Access the API
start http://localhost:8080

# Stop everything
docker compose down
```

---

**🎊 Congratulations! Your complete Docker environment is ready!**

All three services are running in containers! 🐳🚀

