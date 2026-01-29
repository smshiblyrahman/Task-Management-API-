# Task Management API

A comprehensive ASP.NET Core Web API for managing tasks, projects, and users with JWT authentication.

## Features

- **Authentication & Authorization**: JWT-based authentication with refresh tokens
- **User Management**: User registration, login, profile management, and role-based access control
- **Project Management**: Create, update, and manage projects with team members
- **Task Management**: Full CRUD operations for tasks with status tracking and priorities
- **Pagination & Filtering**: Advanced querying with pagination, sorting, and filtering
- **Soft Delete**: Entities are soft-deleted instead of permanently removed
- **Exception Handling**: Global exception middleware for consistent error responses
- **Swagger Documentation**: Interactive API documentation

## Prerequisites

- .NET 8.0 SDK
- SQL Server (LocalDB or SQL Server Express)
- Visual Studio 2022, VS Code, or Rider (optional)

## Getting Started

### 1. Install Dependencies

```bash
cd TaskManagementAPI
dotnet restore
```

### 2. Update Connection String

Update the connection string in `appsettings.json` or `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TaskManagementDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

### 3. Create Database and Run Migrations

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. Run the Application

```bash
dotnet run
```

The API will be available at:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `https://localhost:5001` (root URL)

## Default Admin Account

After running migrations, a default admin account is seeded:

- **Email**: `admin@taskmanager.com`
- **Password**: `Admin@123`

## API Endpoints

### Authentication
- `POST /api/auth/register` - Register a new user
- `POST /api/auth/login` - Login and get tokens
- `POST /api/auth/refresh-token` - Refresh access token
- `POST /api/auth/revoke-token` - Revoke refresh token (logout)
- `POST /api/auth/change-password` - Change password [Auth]

### Users
- `GET /api/users` - Get all users [Admin]
- `GET /api/users/me` - Get current user profile [Auth]
- `GET /api/users/{id}` - Get user by ID [Admin]
- `PUT /api/users/me` - Update current user profile [Auth]
- `PUT /api/users/{id}` - Update user [Admin]
- `DELETE /api/users/{id}` - Delete user [Admin]
- `POST /api/users/{id}/activate` - Activate user [Admin]
- `POST /api/users/{id}/deactivate` - Deactivate user [Admin]
- `POST /api/users/{id}/change-role` - Change user role [Admin]

### Projects
- `GET /api/projects` - Get all projects [Auth]
- `GET /api/projects/{id}` - Get project by ID [Auth]
- `GET /api/projects/{id}/details` - Get project with details [Auth]
- `POST /api/projects` - Create project [Auth]
- `PUT /api/projects/{id}` - Update project [Auth/Owner]
- `DELETE /api/projects/{id}` - Delete project [Auth/Owner]
- `POST /api/projects/{id}/members/{memberId}` - Add member [Auth/Owner]
- `DELETE /api/projects/{id}/members/{memberId}` - Remove member [Auth/Owner]

### Tasks
- `GET /api/tasks` - Get all tasks [Auth]
- `GET /api/tasks/{id}` - Get task by ID [Auth]
- `GET /api/tasks/my-tasks` - Get my assigned tasks [Auth]
- `GET /api/tasks/statistics` - Get task statistics [Auth]
- `POST /api/tasks` - Create task [Auth]
- `PUT /api/tasks/{id}` - Update task [Auth]
- `PATCH /api/tasks/{id}/status` - Update task status [Auth]
- `DELETE /api/tasks/{id}` - Delete task [Auth]

## Testing with Swagger

1. Navigate to `https://localhost:5001` in your browser
2. Click "Authorize" button
3. Enter: `Bearer YOUR_ACCESS_TOKEN`
4. Test the endpoints

## Project Structure

```
TaskManagementAPI/
├── Controllers/          # API Controllers
├── Data/                # DbContext
├── DTOs/                # Data Transfer Objects
├── Entities/            # Domain Models
├── Enums/               # Enumerations
├── Helpers/             # AutoMapper profiles
├── Middleware/          # Custom middleware
├── Repositories/        # Data access layer
└── Services/            # Business logic layer
```

## Technologies Used

- ASP.NET Core 8.0
- Entity Framework Core
- JWT Authentication
- AutoMapper
- Serilog
- Swagger/OpenAPI
- BCrypt.Net

## License

This project is provided as-is for educational purposes.
