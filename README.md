# TodoApi – Task Management REST API

## Overview

TodoApi is a RESTful Web API developed using **ASP.NET Core Minimal APIs, C#, Entity Framework Core, and SQLite** to manage tasks.

The application supports task management operations with JWT-based authentication and role-based authorization. It also includes pagination, input validation, centralized exception handling, and unit testing using xUnit.

## Features

### 1. Task Management (CRUD Operations)

- **Create Task:** Add new tasks with title validation.
- **Get All Tasks:** Retrieve tasks with pagination support.
- **Get Task by ID:** Retrieve an individual task using its ID.
- **Get Pending Tasks:** Retrieve tasks that are not completed.
- **Update Task:** Update task titles and completion status.
- **Delete Task:** Delete tasks with Admin role authorization.

### 2. JWT Authentication

Implemented JWT-based authentication to secure API endpoints.

- Created a login endpoint to authenticate users.
- Generate JWT tokens after successful authentication.
- Include username and role information as claims in the token.
- Configure JWT Bearer authentication using `AddAuthentication()` and `AddJwtBearer()`.
- Validate token signatures using a symmetric security key.
- Set token expiration to one hour.
- Protect task endpoints using `RequireAuthorization()`.

### 3. Role-Based Authorization

Implemented role-based access control using JWT claims.

- Two roles: **Admin** and **User**.
- Both Admin and User can access protected task endpoints.
- Only Admin users can delete tasks.
- Used `RequireAuthorization()` to protect endpoints.
- Used `RequireAuthorization(policy => policy.RequireRole("Admin"))` to restrict deletion to Admin users.

### 4. Pagination

Implemented pagination to retrieve tasks efficiently.

- Supports `page` and `size` query parameters.
- Uses `Skip()` and `Take()` to retrieve records.
- Orders tasks before applying pagination.
- Validates and clamps page and size values.
- Provides default pagination values when parameters are omitted.
- Returns paginated task data along with the total record count.

Example:

```http
GET /tasks?page=1&size=10
```

### 5. Input Validation

- Implemented task title validation.
- Prevents null, empty, or whitespace-only titles.
- Restricts task titles to a maximum of 100 characters.
- Separates validation logic into a dedicated `TaskRules` class.
- Returns appropriate error responses for invalid input.

### 6. Centralized Exception Handling

Implemented centralized exception handling using `UseExceptionHandler()`.

- Captures unhandled application exceptions.
- Logs errors using `ILogger`.
- Records the request path associated with an error.
- Returns a consistent HTTP 500 response without exposing internal exception details to clients.

### 7. Unit Testing with xUnit

Created a separate `TodoApi.Tests` project to test task title validation.

Test cases include:

- Null title.
- Empty title.
- Whitespace-only title.
- Valid title.
- Title exceeding 100 characters.
- Title containing exactly 100 characters.

Testing concepts implemented:

- `[Fact]` and `[Theory]`.
- `[InlineData]`.
- Arrange, Act, Assert (AAA) pattern.
- Assertions using `Assert.Equal()` and `Assert.Null()`.

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Backend programming |
| ASP.NET Core Minimal APIs | REST API development |
| .NET 9 | Development framework |
| Entity Framework Core | Database operations |
| SQLite | Database |
| JWT Bearer Authentication | API authentication |
| Role-Based Authorization | Access control |
| xUnit | Unit testing |
| HTML, CSS, JavaScript | Frontend integration |

## API Endpoints

| HTTP Method | Endpoint | Description | Access |
|---|---|---|---|
| POST | `/login` | Authenticate and generate JWT | Public |
| GET | `/tasks` | Retrieve paginated tasks | Admin, User |
| GET | `/tasks/pending` | Retrieve pending tasks | Admin, User |
| GET | `/tasks/{id}` | Retrieve task by ID | Admin, User |
| POST | `/tasks` | Create a task | Admin, User |
| PUT | `/tasks/{id}` | Update a task | Admin, User |
| DELETE | `/tasks/{id}` | Delete a task | Admin only |

## Authentication Flow

1. The client sends username and password to `/login`.
2. The API validates the credentials.
3. A JWT token is generated with username and role claims.
4. The client includes the token in the Authorization header for protected endpoints.
5. JWT Bearer authentication validates the token.
6. Authorization checks whether the user has permission to access the requested endpoint.

Example Authorization header:

```http
Authorization: Bearer <your-jwt-token>
```

## Database

Used SQLite with Entity Framework Core.

### TaskItem Entity

| Property | Data Type | Description |
|---|---|---|
| Id | int | Unique task identifier |
| Title | string | Task title |
| Done | bool | Indicates whether the task is completed |

Used `DbContext` and `DbSet` to interact with the SQLite database.

## Exception Handling

Configured a centralized exception handler to ensure that unexpected application errors are logged and returned as consistent error responses.

Example response:

```json
{
  "error": "Something went wrong"
}
```

## Getting Started

### Prerequisites

- .NET 9 SDK
- Visual Studio or Visual Studio Code
- SQLite

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/amith-shaji/TodoApi.git
   ```

2. Navigate to the project directory:

   ```bash
   cd TodoApi
   ```

3. Restore dependencies:

   ```bash
   dotnet restore
   ```

4. Configure the database connection string and JWT key in `appsettings.json`.

5. Apply database migrations if required:

   ```bash
   dotnet ef database update
   ```

6. Run the application:

   ```bash
   dotnet run
   ```

7. Run unit tests:

   ```bash
   dotnet test
   ```

## Learning Outcomes

Through this project, I gained practical experience in:

- Building RESTful APIs using ASP.NET Core Minimal APIs.
- Understanding HTTP methods and status codes.
- Implementing CRUD operations using Entity Framework Core.
- Working with SQLite databases.
- Implementing JWT authentication.
- Understanding claims and role-based authorization.
- Securing API endpoints based on user roles.
- Implementing pagination using `Skip()` and `Take()`.
- Validating user input and handling invalid requests.
- Implementing centralized exception handling and logging.
- Writing unit tests using xUnit.
- Understanding SQL injection, parameterized queries, and safe data handling.
- Debugging and testing .NET applications.

---

**Project:** TodoApi – Task Management REST API  
**Framework:** ASP.NET Core (.NET 9)  
**Architecture:** Minimal API  
**Database:** SQLite  
**ORM:** Entity Framework Core  
**Authentication:** JWT Bearer  
**Testing:** xUnit
