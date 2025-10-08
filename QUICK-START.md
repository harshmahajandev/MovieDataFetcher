# 🚀 Quick Start - Movie Data Fetcher

## Run Everything in Docker

### 1. Build and Start
```powershell
docker compose build
docker compose up -d
```

### 2. Access Your API
```
http://localhost:8080
```

### 3. View Logs
```powershell
docker compose logs -f
```

### 4. Stop
```powershell
docker compose down
```

---

## What's Running?

| Service | Port | URL |
|---------|------|-----|
| Web API | 8080 | http://localhost:8080 |
| SQL Server | 1433 | localhost,1433 |
| Service Bus | 5672 | localhost:5672 |

---

## Common Commands

```powershell
# Rebuild after code changes
docker compose up -d --build

# View specific service logs
docker logs movie-fetcher-web
docker logs movie-fetcher-sqlserver
docker logs movie-fetcher-servicebus

# Restart a service
docker compose restart movie-fetcher-web

# Check status
docker compose ps
```

---

## Queues Available

- `movie-metadata`
- `movie-poster`

Namespace: `sbemulatorns`

---

For complete documentation, see **SETUP-COMPLETE.md**

