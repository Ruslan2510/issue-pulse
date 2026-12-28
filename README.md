# IssuePulse

Syncs issues from GitHub repositories and provides an analytics API:
throughput, time to close, top labels.

## Stack
.NET 10, ASP.NET Core, EF Core, PostgreSQL, background workers, Docker

## Status
🚧 In development

## Prerequisites
- .NET 10 SDK
- Docker Desktop
- EF Core CLI: `dotnet tool install --global dotnet-ef --version 10.0.16`

## Run locally
```bash
docker compose up -d
dotnet user-secrets set "Jwt:Key" "<any random string, 32+ characters>" --project src/IssuePulse.Api
dotnet ef database update --project src/IssuePulse.Infrastructure --startup-project src/IssuePulse.Api
dotnet run --project src/IssuePulse.Api
```
Health check: `GET /api/ping`

> The credentials in `docker-compose.yml` are for local development only.