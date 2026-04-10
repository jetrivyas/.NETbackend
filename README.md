# UserManagementAPI

An ASP.NET Core Web API (.NET 8) with custom middleware for logging, error handling, and token-based authentication. Built using a GitHub Copilot-assisted development workflow.

---

## Project Overview

A RESTful CRUD API for managing users stored in memory. No database required. The focus is on demonstrating a clean middleware pipeline and structured API design.

---

## Middleware Explanation

Three custom middleware components are registered in `Program.cs` in a specific order:

### 1. ErrorHandlingMiddleware (First)
Wraps the entire pipeline. Catches any unhandled exception and returns:
```json
{ "error": "Internal server error." }
```
with HTTP status `500`.

### 2. AuthenticationMiddleware (Second)
Checks every request for an `Authorization` header containing the token `mysecrettoken`.
- Missing header → `401 Unauthorized`
- Wrong token → `401 Unauthorized`
- Valid token → request continues

### 3. LoggingMiddleware (Last)
Logs the HTTP method, request path, and response status code to the console/log output.

---

## How GitHub Copilot Was Used

The development followed a comment-first approach to simulate Copilot-assisted coding:

1. Write a descriptive comment explaining the intent (e.g., `// Middleware to log request and response details`)
2. Let Copilot generate the implementation based on the comment
3. Review and keep the comment in the final code as documentation

This pattern is visible throughout the codebase — every class and method starts with a comment describing its purpose before the implementation.

---

## API Endpoints

All endpoints require the `Authorization: mysecrettoken` header.

| Method | Endpoint        | Description        |
|--------|-----------------|--------------------|
| GET    | /users          | Get all users      |
| GET    | /users/{id}     | Get user by ID     |
| POST   | /users          | Create a new user  |
| PUT    | /users/{id}     | Update a user      |
| DELETE | /users/{id}     | Delete a user      |

---

## Testing Steps

### Run the API
```bash
cd UserManagementAPI
dotnet run
```
The API will start on `http://localhost:5000` (or the port shown in the console).

### Valid token — should work
```bash
curl -H "Authorization: mysecrettoken" http://localhost:5000/users
```

### Invalid token — 401
```bash
curl -H "Authorization: wrongtoken" http://localhost:5000/users
```

### No token — 401
```bash
curl http://localhost:5000/users
```

### Trigger 500 error (example — hit a non-existent route that throws)
The error handler will catch any unhandled exception and return:
```json
{ "error": "Internal server error." }
```

### Create a user
```bash
curl -X POST http://localhost:5000/users \
  -H "Authorization: mysecrettoken" \
  -H "Content-Type: application/json" \
  -d '{"name":"Charlie","email":"charlie@example.com"}'
```

---

## Project Structure

```
UserManagementAPI/
├── Controllers/
│   └── UsersController.cs
├── Middleware/
│   ├── ErrorHandlingMiddleware.cs
│   ├── AuthenticationMiddleware.cs
│   └── LoggingMiddleware.cs
├── Models/
│   └── User.cs
├── Program.cs
└── README.md
```
