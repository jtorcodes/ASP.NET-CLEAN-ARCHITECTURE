# ASP.NET Clean Architecture Web API

## Overview

This repository implements a clean architecture ASP.NET Core Web API with:
- layered `Domain`, `Application`, `Infrastructure`, and `Presentation` projects
- repository + unit of work persistence boundaries
- local user authentication with JWT access tokens
- refresh-token backed session management
- device-aware session metadata for enterprise-friendly session handling
- no external OAuth providers or third-party login dependencies

## Architecture

The solution is structured as follows:
- `Server/src/Domain` - domain models and shared business entities
- `Server/src/Application` - CQRS-style commands, queries, validators, handlers, and interfaces
- `Server/src/Infrastructure` - EF Core persistence, repository implementations, services, and migrations
- `Server/src/Presentation` - ASP.NET Core API setup, controllers, middleware, and dependency injection

### Persistence Pattern

The project separates read/query operations from write operations:
- `IUserRepository` is query-only and serves read side requests
- `IUnitOfWork` stages create/update operations and commits them with `SaveChangesAsync()`
- repository implementations do not directly call `SaveChangesAsync()`

This provides a clean unit of work boundary and supports centralized transaction management.

## Authentication and Session Management

The API uses:
- JWT access tokens for authenticated requests
- server-issued refresh tokens persisted in the database
- secure HTTP-only cookies to store refresh tokens and a device identifier

### Device-aware sessions

Each login/register session is associated with a device ID and optional device metadata:
- `DeviceId` is persisted in a cookie named `server.device`
- refresh tokens are stored in `server.refresh`
- `AuthSession` tracks `DeviceName`, `UserAgent`, `IpAddress`, `CreatedAt`, `ExpiresAt`, `LastUsedAt`, and `RevokedAt`

This design enables session revocation and refresh handling per device without requiring external providers.

## API Endpoints

### Authentication

`POST /api/auth/register`
- Registers a new user
- Accepts JSON payload:
  - `email`
  - `password`
  - optional `deviceId`, `deviceName`, `userAgent`, `ipAddress`
- Issues access token in response and stores refresh token in an HTTP-only cookie

`POST /api/auth/login`
- Authenticates existing user credentials
- Accepts JSON payload:
  - `email`
  - `password`
  - optional `deviceId`, `deviceName`, `userAgent`, `ipAddress`
- Issues access token and refresh token cookie for the session

`POST /api/auth/refresh`
- Refreshes the access token using the existing refresh token cookie and device ID cookie
- Sets a new refresh token cookie on success

`POST /api/auth/logout`
- Revokes the current session refresh token
- Clears the refresh token cookie

### Notes

- Refresh sessions are device-scoped, so multiple device logins can coexist safely.
- The API is designed for a future React or SPA client that can preserve cookies and send device metadata via headers.

## Configuration

The `Server/src/Presentation/appsettings.Development.json` file includes the local development settings:

```json
{
  "Jwt": {
    "SecretKey": "dev-secret-key-dev-secret-key-dev-secret-key",
    "Issuer": "Server",
    "Audience": "ServerClient",
    "ExpiryMinutes": 60
  },
  "Auth": {
    "RefreshTokenExpiryDays": 7
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=DESKTOP-HJ4DUO7\\SQLEXPRESS;Database=MyAppDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

### Important config keys
- `Jwt:SecretKey` - signing key for JWT tokens
- `Jwt:Issuer` and `Jwt:Audience` - token validation values
- `Jwt:ExpiryMinutes` - access token lifetime
- `Auth:RefreshTokenExpiryDays` - refresh token lifetime
- `ConnectionStrings:DefaultConnection` - SQL Server database connection string

## Running Locally

1. Open the `Server.slnx` solution in Visual Studio or your editor.
2. Ensure the SQL Server instance in `ConnectionStrings:DefaultConnection` is available.
3. Apply EF Core migrations or let the app create the database from migrations.
4. Run the `Server/src/Presentation` project.

### Recommended commands

```powershell
cd "c:\Users\Myhr Grace\Desktop\Codes\Active\ASP.NET-CLEAN-ARCHITECTURE\Server\src\Presentation"
dotnet run
```

If migrations are needed:

```powershell
cd "c:\Users\Myhr Grace\Desktop\Codes\Active\ASP.NET-CLEAN-ARCHITECTURE\Server\src\Infrastructure"
dotnet ef database update --project "..\Infrastructure\Infrastructure.csproj" --startup-project "..\Presentation\Presentation.csproj"
```

## Key Files

- `Server/src/Presentation/Program.cs` - app startup and middleware pipeline
- `Server/src/Presentation/Extensions/ServiceCollectionExtensions.cs` - DI registration, auth configuration
- `Server/src/Presentation/Controllers/AuthController.cs` - auth endpoints and cookie handling
- `Server/src/Application/Interfaces/Repository/IUserRepository.cs` - read-only user repository contract
- `Server/src/Application/Interfaces/Repository/IUnitOfWork.cs` - persistence boundary
- `Server/src/Domain/Models/AuthSession.cs` - persisted session entity
- `Server/src/Infrastructure/Services/TokenService.cs` - JWT token creation
- `Server/src/Infrastructure/Services/RefreshTokenService.cs` - refresh token generation and hashing

## Notes for Future Development

- Add protected user profile and session management endpoints
- Add refresh token cleanup or scheduled pruning for expired sessions
- Add multi-factor authentication if stronger enterprise security is required
- Add frontend integration guidance for cookie-based auth and device metadata headers

## License

This project is provided as-is for enterprise-style local authentication and clean architecture reference.
