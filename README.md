# UserManagementAPI

Minimal ASP.NET Core Web API with in-memory CRUD endpoints for `User`.

Prerequisites:
- .NET SDK 8 installed and `dotnet` on PATH.

Build and run:

```powershell
dotnet restore
dotnet build
dotnet run
```

Authentication
--------------

This API is secured with JWT bearer tokens. For development you can obtain a token from `POST /api/auth/token` with JSON body:

```
{
	"email": "admin@example.com",
	"password": "password"
}
```

Use the returned `access_token` in the `Authorization: Bearer <token>` header for subsequent requests to `/api/users`.

Important: Replace `Jwt:Key` in `appsettings.json` with a secure secret for non-development environments.

Endpoints:
- `GET /api/users` - list users
- `GET /api/users/{id}` - get user
- `POST /api/users` - create user (JSON body)
- `PUT /api/users/{id}` - update user (JSON body)
- `DELETE /api/users/{id}` - delete user
