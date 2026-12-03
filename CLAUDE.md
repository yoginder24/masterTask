# MasterTask - AI Development Instructions

## 1. Project Overview

MasterTask is a production-ready task management application.

### Technology Stack

- Frontend: Angular 21
- Backend: ASP.NET Core 10 Web API
- Database: SQL Server 2022
- ORM: Entity Framework Core 10
- Authentication: ASP.NET Core Identity + JWT
- Architecture: Clean Architecture
- Frontend Styling: SCSS
- Testing: xUnit and Angular testing tools
- Containerization: Docker

## 2. Architecture Rules

Backend projects:

- MasterTask.Domain
- MasterTask.Application
- MasterTask.Infrastructure
- MasterTask.Api

Dependency direction:

- Domain has no external project dependencies.
- Application depends on Domain.
- Infrastructure depends on Application and Domain.
- Api depends on Application and Infrastructure.

Frontend:

- Use Angular standalone components.
- Use feature-based folder structure.
- Use lazy-loaded routes.
- Use Angular signals for local state.
- Use typed reactive forms.
- Use HttpClient for API communication.

## 3. Coding Standards

- Write clean, readable, maintainable code.
- Use meaningful names.
- Follow SOLID principles.
- Avoid duplicate code.
- Use dependency injection.
- Use async/await for asynchronous operations.
- Add comments only when necessary.
- Never use fake or mock persistence in production code.

## 4. Security Rules

- Never hardcode passwords or secrets.
- Use ASP.NET Core Identity password hashing.
- Validate all input on the backend.
- Enforce authorization on the server.
- Use JWT authentication.
- Store refresh tokens as hashes in the database.
- Never expose sensitive information in API responses.
- Use HTTPS in production.

## 5. Database Rules

- Use Entity Framework Core 10.
- Follow Code First migrations.
- Use SQL Server.
- Add appropriate database indexes.
- Use foreign keys and constraints.
- Never delete or modify production data without approval.

## 6. API Standards

- RESTful API endpoints.
- Base route: /api/v1
- JSON responses using camelCase.
- Use DTOs.
- Use pagination for list endpoints.
- Use FluentValidation.
- Use RFC 7807 ProblemDetails for errors.

## 7. Testing Rules

- Write unit tests for business logic.
- Write integration tests for APIs.
- Test authorization and authentication.
- Test validation failures.
- Run tests before completing a feature.

## 8. AI Development Workflow

Before coding:

1. Inspect existing files.
2. Understand project structure.
3. Explain the implementation plan.
4. Identify affected files.

During coding:

1. Implement one feature at a time.
2. Explain every created or modified file.
3. Follow existing architecture.
4. Do not overwrite unrelated files.

After coding:

1. Build the application.
2. Run relevant tests.
3. Fix errors.
4. Summarize changes.
5. Explain how to verify the feature.

## 9. Important Instructions

- Do not skip project phases.
- Do not generate the entire application in one step.
- Do not introduce unnecessary dependencies.
- Ask before destructive operations.
- Do not claim a feature is complete without verification.
- Keep code beginner-friendly and production-oriented.

## 10. Current Development Phase

Phase 0: Foundation

Current tasks:

- Initialize Git.
- Configure project instructions.
- Create ASP.NET Core Clean Architecture solution.
- Create Angular 21 application.
- Configure Docker SQL Server.
- Configure health endpoints.
- Prepare CI workflow.
