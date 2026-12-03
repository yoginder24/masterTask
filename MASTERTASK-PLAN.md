# MasterTask: PRD, Architecture, and Roadmap

Status: **DRAFT, awaiting approval. No implementation has started.**

---

## 1. Requirements

### 1.1 Problem
Individuals and small teams need one place to create tasks, assign them, track progress, and see what is overdue. The app must be secure (login and roles) and production-ready, and it doubles as a learning project for AI-assisted development.

### 1.2 Assumptions (confirm in Section 9)
- Small teams (up to about 50 users) in a single organization. No multi-tenancy in MVP.
- Web only (desktop browsers). No mobile app, no real-time push in MVP.
- Self-registration is off by default. An Admin creates users.
- English UI only.

### 1.3 Actors and roles

| Role | Scope | Can do |
|---|---|---|
| **Admin** | Global | Manage users (create, deactivate, change global role), view and manage all projects |
| **User** | Global | Log in, see projects they are members of, create projects |
| **Project Owner** | Per project | Edit project, manage members, manage all tasks in project, delete project |
| **Project Member** | Per project | Create and edit tasks in project, comment, change status of assigned or any task |

Authorization is enforced on the server. The UI only hides controls for convenience.

### 1.4 Functional requirements (MVP)

| ID | Requirement | Priority |
|---|---|---|
| FR-01 | Login with email and password; logout | Must |
| FR-02 | JWT access token with refresh token rotation | Must |
| FR-03 | Admin creates, deactivates, and lists users | Must |
| FR-04 | Create, edit, archive, and delete projects | Must |
| FR-05 | Add and remove project members; set member or owner role | Must |
| FR-06 | Create, edit, and delete tasks (title, description, priority, due date, status, assignee) | Must |
| FR-07 | Task statuses: `ToDo`, `InProgress`, `Review`, `Done` | Must |
| FR-08 | Task priorities: `Low`, `Medium`, `High`, `Critical` | Must |
| FR-09 | Filter and sort tasks by status, priority, assignee, due date; paginated list | Must |
| FR-10 | Comments on tasks | Should |
| FR-11 | Overdue indicator on tasks past due date | Should |
| FR-12 | Dashboard: my open tasks, overdue count, tasks by status | Should |
| FR-13 | Activity log per task (who changed what, when) | Could |
| FR-14 | CSV export of tasks | Could |

### 1.5 Non-functional requirements

| Area | Target |
|---|---|
| Security | OWASP ASVS L1 baseline; hashed passwords (ASP.NET Core Identity, PBKDF2); no secrets in source; HTTPS only in production; input validation on server |
| Performance | p95 API response under 300 ms for list endpoints at 10k tasks; list endpoints paginated (max page size 100) |
| Availability | Single-instance deployment in MVP; health endpoint for container orchestration |
| Maintainability | Clean architecture layers; unit test coverage target 80% on Application layer |
| Observability | Structured logs (Serilog), request IDs, global exception handling with RFC 7807 problem details |
| Portability | Everything runs with `docker compose up` locally |

### 1.6 Out of scope for MVP
Multi-tenancy, SSO or OAuth providers, email notifications, real-time updates (SignalR), file attachments, mobile apps, Kanban drag-and-drop (planned for later phase).

---

## 2. Product scope and user flows

**Flow A: Admin onboards a team member**
Admin logs in → Users page → Create user (email, temp password) → user logs in and changes password.

**Flow B: Create a project and work on tasks**
User logs in → Projects → New project → adds members → opens project → creates task → assigns it → member moves task to `InProgress` then `Done`.

**Flow C: See my work**
User opens Dashboard → sees open tasks assigned to them, overdue count, and status breakdown.

---

## 3. System architecture

### 3.1 Context diagram

```mermaid
flowchart LR
    U[Browser user] -->|HTTPS| FE[Angular 21 SPA]
    FE -->|HTTPS JSON + JWT| API[ASP.NET Core 10 Web API]
    API -->|EF Core| DB[(SQL Server 2022)]
    API -->|Serilog| LOG[Console / log sink]
```

### 3.2 Containers (Docker Compose)

| Container | Image | Port | Purpose |
|---|---|---|---|
| `web` | nginx serving Angular build | 80 / 443 | Static SPA; proxies `/api` to `api` |
| `api` | ASP.NET Core 10 runtime | 8080 (internal) | REST API, migrations on startup (dev only) |
| `db` | `mcr.microsoft.com/mssql/server:2022` | 1433 (internal) | Data store |

### 3.3 Backend: clean architecture

Dependency direction points inward: `Api → Application → Domain`, and `Infrastructure → Application`.

| Layer | Responsibility | Depends on |
|---|---|---|
| **Domain** | Entities, value objects, enums, domain rules (e.g. status transitions) | nothing |
| **Application** | Use cases (commands/queries via MediatR-style handlers or simple services), DTOs, validation, interfaces (`IProjectRepository`, `ICurrentUser`, `IDateTime`) | Domain |
| **Infrastructure** | EF Core `DbContext`, repositories, Identity, JWT token service, email stub | Application |
| **Api** | Controllers (or minimal endpoints), auth middleware, problem-details handler, DI composition root | Application, Infrastructure |

SOLID notes: interfaces for every external concern (DB, clock, token issuer) so handlers are unit-testable; one handler per use case (Single Responsibility); authorization checks are policies, not scattered `if` statements (Open/Closed).

### 3.4 Frontend: Angular 21

- Standalone components only (no NgModules), signals for local state, `inject()` for DI.
- Feature-based folders; lazy-loaded routes per feature.
- HTTP via `HttpClient` with an auth interceptor (attaches access token, refreshes on 401 once).
- Route guards: `authGuard`, `roleGuard(['Admin'])`.
- Forms: typed reactive forms.
- Styling: plain SCSS with design tokens; no heavy UI kit in MVP (keeps bundle small and learning focus clear).

### 3.5 Authentication and authorization design

- **Login**: `POST /api/auth/login` returns short-lived access token (15 min, JWT, HS256 via secret from environment) and refresh token (7 days, stored hashed in DB, rotated on use).
- **Password storage**: ASP.NET Core Identity `PasswordHasher` (PBKDF2, 100k+ iterations).
- **Global roles**: `Admin`, `User` (Identity roles).
- **Project roles**: stored in `ProjectMembers` table; checked by a custom authorization handler that loads membership for the resource (`projectId`).
- **Lockout**: Identity lockout after 5 failed attempts, 15 min.
- **Transport**: HTTPS, HSTS, CORS restricted to the SPA origin.

---

## 4. Database design (ER diagram)

```mermaid
erDiagram
    USERS ||--o{ PROJECT_MEMBERS : "belongs to"
    PROJECTS ||--o{ PROJECT_MEMBERS : "has"
    PROJECTS ||--o{ TASKS : "contains"
    USERS ||--o{ TASKS : "assigned to"
    USERS ||--o{ TASKS : "created by"
    TASKS ||--o{ COMMENTS : "has"
    USERS ||--o{ COMMENTS : "writes"
    USERS ||--o{ REFRESH_TOKENS : "owns"

    USERS {
        uniqueidentifier Id PK
        nvarchar256 Email UK
        nvarchar100 FirstName
        nvarchar100 LastName
        nvarchar256 PasswordHash
        bit IsActive
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }
    ROLES {
        uniqueidentifier Id PK
        nvarchar50 Name UK "Admin | User"
    }
    USER_ROLES {
        uniqueidentifier UserId PK,FK
        uniqueidentifier RoleId PK,FK
    }
    PROJECTS {
        uniqueidentifier Id PK
        nvarchar150 Name
        nvarchar2000 Description
        bit IsArchived
        uniqueidentifier CreatedById FK
        datetime2 CreatedAt
        datetime2 UpdatedAt
        rowversion RowVersion
    }
    PROJECT_MEMBERS {
        uniqueidentifier ProjectId PK,FK
        uniqueidentifier UserId PK,FK
        nvarchar20 Role "Owner | Member"
        datetime2 JoinedAt
    }
    TASKS {
        uniqueidentifier Id PK
        uniqueidentifier ProjectId FK
        nvarchar200 Title
        nvarchar4000 Description
        nvarchar20 Status "ToDo | InProgress | Review | Done"
        nvarchar20 Priority "Low | Medium | High | Critical"
        uniqueidentifier AssigneeId FK "nullable"
        uniqueidentifier CreatedById FK
        date DueDate "nullable"
        datetime2 CreatedAt
        datetime2 UpdatedAt
        rowversion RowVersion
    }
    COMMENTS {
        uniqueidentifier Id PK
        uniqueidentifier TaskId FK
        uniqueidentifier AuthorId FK
        nvarchar2000 Body
        datetime2 CreatedAt
    }
    REFRESH_TOKENS {
        uniqueidentifier Id PK
        uniqueidentifier UserId FK
        nvarchar128 TokenHash UK
        datetime2 ExpiresAt
        datetime2 RevokedAt "nullable"
        datetime2 CreatedAt
    }
```

Design notes:
- Identity tables (`AspNetUsers`, `AspNetRoles`, …) are generated by ASP.NET Core Identity. The diagram shows the logical model; the physical names will follow Identity conventions.
- `RowVersion` gives optimistic concurrency for edits.
- Indexes: `TASKS(ProjectId, Status)`, `TASKS(AssigneeId, DueDate)` for dashboard queries; `PROJECT_MEMBERS(UserId)` for "my projects".
- Soft delete is not used for tasks in MVP; projects use `IsArchived` instead.
- Status and priority are stored as strings, with a check constraint, for readability in SQL.

---

## 5. API contracts

Base path: `/api/v1`. JSON, camelCase. Errors use RFC 7807 problem details. Auth: `Authorization: Bearer <accessToken>` unless marked *public*.

### 5.1 Auth

| Method | Path | Auth | Request | Response |
|---|---|---|---|---|
| POST | `/auth/login` | public | `{ email, password }` | `200 { accessToken, refreshToken, expiresIn, user }` |
| POST | `/auth/refresh` | public | `{ refreshToken }` | `200 { accessToken, refreshToken, expiresIn }` |
| POST | `/auth/logout` | user | `{ refreshToken }` | `204` |
| GET | `/auth/me` | user | — | `200 { id, email, firstName, lastName, roles[] }` |
| POST | `/auth/change-password` | user | `{ currentPassword, newPassword }` | `204` |

### 5.2 Users (Admin)

| Method | Path | Auth | Notes | Response |
|---|---|---|---|---|
| GET | `/users?search=&page=&pageSize=` | Admin | paginated | `200 PagedResult<UserDto>` |
| POST | `/users` | Admin | `{ email, firstName, lastName, temporaryPassword, role }` | `201 UserDto` |
| PATCH | `/users/{id}` | Admin | `{ firstName?, lastName?, role?, isActive? }` | `200 UserDto` |

### 5.3 Projects

| Method | Path | Auth | Notes | Response |
|---|---|---|---|---|
| GET | `/projects?includeArchived=false&page=&pageSize=` | user | Admin sees all; others see member projects | `200 PagedResult<ProjectDto>` |
| POST | `/projects` | user | `{ name, description }`; creator becomes Owner | `201 ProjectDto` |
| GET | `/projects/{id}` | Member | | `200 ProjectDetailDto` (includes members) |
| PUT | `/projects/{id}` | Owner | `{ name, description }`, requires `rowVersion` | `200 ProjectDto` |
| POST | `/projects/{id}/archive` | Owner | | `204` |
| DELETE | `/projects/{id}` | Owner | Hard delete; cascades tasks | `204` |
| POST | `/projects/{id}/members` | Owner | `{ userId, role }` | `201 MemberDto` |
| PATCH | `/projects/{id}/members/{userId}` | Owner | `{ role }` | `200 MemberDto` |
| DELETE | `/projects/{id}/members/{userId}` | Owner | Cannot remove last Owner | `204` |

### 5.4 Tasks

| Method | Path | Auth | Notes | Response |
|---|---|---|---|---|
| GET | `/projects/{projectId}/tasks?status=&priority=&assigneeId=&dueBefore=&sort=dueDate:asc&page=&pageSize=` | Member | pageSize max 100 | `200 PagedResult<TaskDto>` |
| POST | `/projects/{projectId}/tasks` | Member | `{ title, description?, priority, dueDate?, assigneeId? }` | `201 TaskDto` |
| GET | `/tasks/{id}` | Member of task's project | | `200 TaskDetailDto` |
| PUT | `/tasks/{id}` | Owner, or Member who created or is assignee | full edit, requires `rowVersion` | `200 TaskDto` |
| PATCH | `/tasks/{id}/status` | same as PUT | `{ status, rowVersion }` | `200 TaskDto` |
| DELETE | `/tasks/{id}` | Owner or creator | | `204` |

Status transitions are enforced in the Domain layer (e.g. `Done` can return to `ToDo` only by Owner). Invalid transitions return `409 Conflict`.

### 5.5 Comments

| Method | Path | Auth | Response |
|---|---|---|---|
| GET | `/tasks/{id}/comments?page=&pageSize=` | Member | `200 PagedResult<CommentDto>` |
| POST | `/tasks/{id}/comments` | Member | `201 CommentDto` |
| DELETE | `/comments/{id}` | author or Owner | `204` |

### 5.6 Dashboard

| Method | Path | Auth | Response |
|---|---|---|---|
| GET | `/dashboard/me` | user | `200 { openAssigned, overdue, byStatus: {ToDo, InProgress, Review, Done}, upcoming[] }` |

### 5.7 Operations

| Method | Path | Auth | Response |
|---|---|---|---|
| GET | `/health/live` | public | `200` |
| GET | `/health/ready` | public | `200` if DB reachable |

### 5.8 Key DTO shapes

```json
TaskDto {
  "id": "guid", "projectId": "guid", "title": "string",
  "status": "ToDo", "priority": "High",
  "assignee": { "id": "guid", "displayName": "string" } | null,
  "dueDate": "2026-12-20" | null, "isOverdue": false,
  "rowVersion": "base64", "updatedAt": "iso-8601"
}

PagedResult<T> { "items": [T], "page": 1, "pageSize": 20, "totalCount": 0 }

ProblemDetails (RFC 7807) { "type", "title", "status", "detail", "errors": { "field": ["msg"] } }
```

---

## 6. Folder structure

```
mastertask/
├── backend/
│   ├── MasterTask.sln
│   ├── src/
│   │   ├── MasterTask.Domain/            # entities, enums, domain rules
│   │   ├── MasterTask.Application/       # use cases, DTOs, validators, interfaces
│   │   ├── MasterTask.Infrastructure/    # EF Core, Identity, JWT, repositories
│   │   │   └── Migrations/
│   │   └── MasterTask.Api/               # controllers, middleware, Program.cs
│   └── tests/
│       ├── MasterTask.Domain.Tests/      # unit
│       ├── MasterTask.Application.Tests/ # unit (handlers, mocked interfaces)
│       └── MasterTask.Api.IntegrationTests/  # WebApplicationFactory + Testcontainers SQL Server
├── frontend/
│   ├── angular.json
│   └── src/app/
│       ├── core/            # auth service, interceptors, guards, api base
│       ├── shared/          # reusable UI components, pipes
│       ├── features/
│       │   ├── auth/        # login, change password
│       │   ├── dashboard/
│       │   ├── projects/    # list, detail, members
│       │   ├── tasks/       # list, form, detail, comments
│       │   └── admin/users/
│       └── app.routes.ts
├── docker/
│   ├── api.Dockerfile
│   ├── web.Dockerfile
│   └── nginx.conf
├── .github/workflows/
│   ├── ci.yml               # build, test, lint on every PR
│   └── cd.yml               # build & push images, deploy on tag
├── docs/
│   ├── PRD.md
│   ├── architecture.md
│   ├── adr/                 # Architecture Decision Records
│   └── api/openapi.json
├── docker-compose.yml
├── docker-compose.override.yml   # local dev defaults
├── .env.example
├── CLAUDE.md                # project rules for Claude Code
└── README.md
```

---

## 7. Technology decisions (ADR summary)

| Decision | Choice | Why |
|---|---|---|
| Auth | ASP.NET Core Identity + JWT | Mature password and lockout handling; avoids writing crypto ourselves |
| ORM | EF Core 10 code-first migrations | Standard, testable, versioned schema |
| Validation | FluentValidation in Application layer | Keeps rules out of controllers |
| Mapping | Manual mapping or a small mapper method | Avoids AutoMapper dependency and its hidden behavior |
| Concurrency | `rowversion` | Prevents lost updates without locks |
| Tests | xUnit, NSubstitute, FluentAssertions, Testcontainers (SQL Server), Angular: Vitest or Jasmine + Playwright for E2E | Real DB in integration tests; no mocks of the DB |
| Logging | Serilog | Structured logs for Docker and cloud |
| Frontend state | Angular signals + services | No NgRx needed at this size |

---

## 8. Roadmap

Each phase ends with working, tested, committed software. One feature per branch, one PR per feature.

| Phase | Deliverable | Exit criteria |
|---|---|---|
| **0. Foundation** | Git repo, `CLAUDE.md`, solution and Angular skeleton, folder structure, `.editorconfig`, Docker Compose with SQL Server, health endpoints, CI running build and empty tests | `docker compose up` starts all three containers; CI green |
| **1. Auth** | Identity, login, refresh, logout, `/auth/me`, Angular login page, auth interceptor, guards, Admin seed | Unit and integration tests for login, refresh rotation, lockout; E2E login test |
| **2. Users admin** | Admin user list, create, deactivate, role change | Only Admin can access (integration test for 403 on User) |
| **3. Projects and membership** | Projects CRUD, members, project-level authorization policy | Tests prove non-members get 404 and members get 403 on Owner-only actions |
| **4. Tasks** | Task CRUD, status transitions, filters, sorting, pagination, overdue flag | Domain tests for transitions; integration tests for filters; list p95 measured |
| **5. Comments and dashboard** | Comments, dashboard endpoint and page | Tests for author-only delete; dashboard numbers verified against seed data |
| **6. Hardening** | Security review (OWASP checklist), rate limiting on login, CORS and HSTS review, performance check with indexes, load test | Checklist signed off; no high-severity findings |
| **7. Delivery** | Production Dockerfiles, nginx, CI/CD pipeline, secrets via environment, deploy to a chosen host (e.g. Azure App Service + Azure SQL, or a VPS with Docker Compose) | Live URL with HTTPS; rollback documented |
| **8. Later (optional)** | Activity log, CSV export, Kanban board, real-time updates | Separate PRD addendum |

### 8.1 Development workflow (applied from Phase 0)
1. Create a feature branch: `feature/auth-login`.
2. Write the failing test first (where practical).
3. Implement the smallest change that passes.
4. Claude Code reviews the diff against `CLAUDE.md` rules; run `/security-review` before merge for Phases 1, 3, and 6.
5. Open a PR; CI must pass; squash merge to `main`.

---

## 9. Open questions (please answer before Phase 0)

1. **Team size and multi-tenancy:** single organization, as assumed?
2. **Self-registration:** should anyone be able to sign up, or only Admins create users?
3. **Deployment target:** local Docker only for now, or a real hosting target (Azure, VPS, other)? This changes Phase 7 significantly.
4. **Kanban board:** needed in MVP, or later?
5. **Notifications:** email on assignment in MVP, or out of scope?
6. **Language and time zone:** English only, and is a single time zone enough for due dates?
7. **Project roles:** is the Owner/Member split enough, or do you need a Viewer (read-only) role?
8. **Your experience level:** should I explain each file in more depth in Phase 0 (recommended), or keep explanations short?

---

## 10. Next step

Once you approve this document (or send changes to Sections 9 and 8), I will:
1. Initialize git in this folder and create `CLAUDE.md` with the project rules.
2. Create the solution and Angular skeleton for Phase 0 only.
3. Explain every file created before committing it.

**Waiting for your approval before any implementation.**
