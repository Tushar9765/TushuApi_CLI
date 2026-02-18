# TushuApi_CLI - Todo API

A minimal ASP.NET Core Web API with SQLite database and Swagger documentation.

## Features

- RESTful API for Todo items (CRUD operations)
- SQLite database
- Swagger/OpenAPI documentation
- Entity Framework Core
- Fully deployed on Azure App Service

## Prerequisites

- .NET 8.0 SDK
- Visual Studio Code or Visual Studio

## Local Development

```powershell
cd TushuApi_CLI
dotnet restore
dotnet build
dotnet run
```

Navigate to `https://localhost:5001/swagger` to access Swagger UI.

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/todo` | Get all todos |
| GET | `/api/todo/{id}` | Get todo by ID |
| POST | `/api/todo` | Create new todo |
| PUT | `/api/todo/{id}` | Update todo |
| DELETE | `/api/todo/{id}` | Delete todo |

## Sample Request/Response

**POST** `/api/todo`
```json
{
  "title": "Learn Azure",
  "isComplete": false
}
```

**Response**
```json
{
  "id": 1,
  "title": "Learn Azure",
  "isComplete": false
}
```

## Azure Deployment

Deployed at: `https://tushuapi.azurewebsites.net`

### Steps taken:
1. Prepared app with `.gitignore` and proper configuration
2. Pushed code to GitHub
3. Created Azure App Service
4. Connected GitHub for continuous deployment
5. Database is automatically created on startup

## Project Structure

```
TushuApi_CLI/
├── Controllers/
│   └── TodoController.cs      # API endpoints
├── Data/
│   └── AppDbContext.cs        # EF Core DbContext
├── Models/
│   └── TodoItem.cs            # Todo model
├── Program.cs                 # App configuration
├── appsettings.json           # Settings
└── TushuApi_CLI.csproj        # Project file
```

## Technologies

- ASP.NET Core 8.0
- Entity Framework Core 7.0
- SQLite
- Swagger/OpenAPI
- Azure App Service
