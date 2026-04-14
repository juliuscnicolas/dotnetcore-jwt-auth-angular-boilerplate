# JWT Auth API Setup Guide

This repository contains the backend API in [src/api/JwtAuthApi](src/api/JwtAuthApi).
The folder structure is prepared so a UI can be added later under `src/ui`.

## Tech Stack

- ASP.NET Core Web API
- MongoDB for application data
- ASP.NET Core JWT authentication with password hashing
- JWT authentication and role-based authorization
- MediatR for CQRS
- Serilog
- MongoDB via Docker for log storage
- MongoDB for the application database

## Prerequisites

- .NET SDK 9.0
- Docker Desktop

Verify the tools:

```powershell
dotnet --version
docker --version
docker compose version
```

## Project Structure

- [JwtAuthApi.sln](JwtAuthApi.sln)
- [docker-compose.yml](docker-compose.yml)
- [src/domain/JwtAuthApi.Domain](src/domain/JwtAuthApi.Domain)
- [src/application/JwtAuthApi.Application](src/application/JwtAuthApi.Application)
- [src/infrastructure/JwtAuthApi.Infrastructure](src/infrastructure/JwtAuthApi.Infrastructure)
- [src/api/JwtAuthApi](src/api/JwtAuthApi)

## Architecture

This solution now follows a Clean Architecture project split:

- `JwtAuthApi.Domain`: core entities and role constants
- `JwtAuthApi.Application`: CQRS requests, handlers, response models, and abstractions
- `JwtAuthApi.Infrastructure`: MongoDB persistence, JWT token generation, password hashing, and startup initialization
- `JwtAuthApi`: ASP.NET Core API project with controllers and composition root

Dependency direction:

- API depends on Application and Infrastructure
- Infrastructure depends on Application and Domain
- Application depends on Domain
- Domain depends on nothing

## First-Time Setup

1. Start MongoDB and mongo-express.

```powershell
docker compose up -d
```

2. Restore dependencies and build the solution.

```powershell
dotnet restore JwtAuthApi.sln
dotnet build JwtAuthApi.sln
```

3. Run the API.

```powershell
dotnet run --project .\src\api\JwtAuthApi\JwtAuthApi.csproj
```

The API creates MongoDB indexes and seeds the admin account on startup.

## Default URLs

- API: `http://localhost:5120`
- Swagger UI: `http://localhost:5120/swagger`
- Swagger JSON: `http://localhost:5120/swagger/v1/swagger.json`
- Mongo Express: `http://localhost:8081`

## Default Admin Account

The application seeds roles and an admin user from [src/api/JwtAuthApi/appsettings.json](src/api/JwtAuthApi/appsettings.json).

- Email: `admin@jwt-auth-api.local`
- Password: `Admin1234`
- Role: `Admin`

Change these values before using the project outside local development.

## Configuration

Main settings are in [src/api/JwtAuthApi/appsettings.json](src/api/JwtAuthApi/appsettings.json).

Key sections:

- `MongoDb`: application database connection and collection names
- `Jwt`: issuer, audience, key, and token expiry
- `Seed`: default admin user values
- `Serilog`: console logging and MongoDB sink settings

## Authentication Flow

Useful endpoints:

- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/auth/me`
- `GET /api/admin/users` for `Admin` role only
- `GET /api/health`

There are example requests in [src/api/JwtAuthApi/JwtAuthApi.http](src/api/JwtAuthApi/JwtAuthApi.http).

## Database Notes

Application data uses MongoDB:

- MongoDB server: `mongodb://localhost:27017`
- application database: `jwt-auth-api`
- users collection: `users`

Logs also use MongoDB through Serilog:

- log database: `jwt-auth-api-logs`
- log collection base name: `api_logs`

Because the sink uses monthly rolling, the actual log collection name may be suffixed by month.

## How To View MongoDB Logs

### Option 1: mongo-express

Open:

```text
http://localhost:8081
```

Then browse to:

- database: `jwt-auth-api` for users
- database: `jwt-auth-api-logs`
- collection: `api_logs` or its rolled monthly variant

### Option 2: MongoDB Compass

Connect using:

```text
mongodb://localhost:27017
```

## Common Commands

Run the API:

```powershell
dotnet run --project .\src\api\JwtAuthApi\JwtAuthApi.csproj
```

Stop Docker services:

```powershell
docker compose down
```

## Development Notes

- Swagger is enabled in development.
- Application users are stored in MongoDB instead of SQLite.
- The API project is intentionally under `src/api` so a frontend can be added later without moving the backend again.
- Application logic lives in `src/application`, core domain types in `src/domain`, and infrastructure adapters in `src/infrastructure`.