# 📘 Course Manager API

A simple and educational ASP.NET Core Web API for course management, designed to practice **SOLID principles** and **DDD-inspired structure**.

This project intentionally uses a **fake in-memory repository** instead of a real database, so you can focus on architecture and endpoint behavior.

## ✨ Main Goals

- Practice clean project organization
- Apply dependency injection correctly
- Separate concerns using use cases
- Simulate persistence without database complexity
- Expose RESTful endpoints for course management

## 🧱 Project Structure

The solution is split into three projects:

- `CourseManager.API`  
  HTTP layer (controllers, DI, middleware configuration).

- `CouseManager.Application`  
  Application layer (use cases, repository contract, fake repository, entities).

- `CourseManager.Communication`  
  Request/response DTOs and shared enums.

## ⚙️ How It Works

- `ICourseRepository` defines the repository contract.
- `FakeCourseRepository` stores data in memory.
- Use cases implement business actions (create, update, list, get by id, delete).
- `CourseController` receives use cases via constructor injection.
- Dependencies are registered in `Program.cs` using ASP.NET Core DI.

Because the repository is registered as `Singleton`, data remains available while the API process is running.

## 🚀 Running the Project

### Prerequisites
- .NET SDK 10

### Steps
1. Clone the repository
2. Open the solution in Visual Studio / VS Code
3. Run the API project (`CourseManager.API`)
4. Access Swagger UI in development mode

Default route pattern:

- `api/course`


## 🔌 Endpoints

Base URL: `api/course`

| Method | Route              | Description             | Success Response         | Error Response                |
|--------|--------------------|-------------------------|-------------------------|-------------------------------|
| POST   | `/api/course`      | Create a new course     | 201 Created             | 400 Bad Request               |
| GET    | `/api/course`      | Get all courses         | 200 OK / 204 No Content |                               |
| GET    | `/api/course/{id}` | Get a course by id      | 200 OK                  | 404 Not Found                 |
| PUT    | `/api/course/{id}` | Update a course by id   | 204 No Content          | 404 Not Found, 400 Bad Request|
| DELETE | `/api/course/{id}` | Delete a course by id   | 204 No Content          | 404 Not Found                 |

## 📝 Notes

- This project is for learning and architecture practice.
- No real database is used.
- For production scenarios, replace `FakeCourseRepository` with a persistent implementation.
