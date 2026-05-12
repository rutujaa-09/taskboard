# Project Task Board

A full-stack task management application built with React + C# / ASP.NET Core Web API, persisting data in SQLite via Entity Framework Core.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/) and npm
- [EF Core CLI tools](https://learn.microsoft.com/en-us/ef/core/cli/dotnet): `dotnet tool install --global dotnet-ef`

## Project Structure

```
taskboard/
├── TaskBoard.Api/          # ASP.NET Core Web API
└── task-board-ui/          # React frontend
```

## Running the Backend

```bash
cd TaskBoard.Api

# Restore packages
dotnet restore

# Apply migrations (creates taskboard.db)
dotnet ef database update

# Run the API (starts on http://localhost:5000)
dotnet run
```

> **Note:** Seed data is applied automatically on first run — you'll see sample projects, tasks, and comments immediately.

> **Swagger UI** is available at `http://localhost:5000/swagger` in development mode.

## Running the Frontend

```bash
cd task-board-ui

# Install dependencies
npm install

# Start the dev server (http://localhost:3000)
npm start
```

The frontend reads the API URL from `.env`:
```
REACT_APP_API_URL=http://localhost:5000
```
Change this if your API runs on a different port.

## Migration Commands

```bash
# Add a new migration
dotnet ef migrations add <MigrationName>

# Apply all pending migrations
dotnet ef database update

# Rollback to a specific migration
dotnet ef database update <MigrationName>
```

## Features

- **Dashboard** — summary stats: total tasks by status, overdue count, due-within-7-days
- **Projects** — CRUD with task count status summary
- **Task Board** — per-project task list with filtering (status, priority), sorting, and pagination
- **Task Detail** — full task view with inline editing and a comment thread
- **Forms** — inline validation errors surfaced from the API

## Design Decisions

- Controllers are intentionally thin — all logic lives in service classes injected via DI.
- `SaveChangesAsync` override in `AppDbContext` handles `CreatedAt` / `UpdatedAt` automatically.
- EF Core cascade deletes: deleting a project removes all its tasks and their comments.
- Global exception middleware returns a clean 500 JSON response, never leaking stack traces.
- React `useApi` hook centralises loading / error state for all API calls.
- `AppContext` manages global notifications and selected project state.
- API base URL is read from `REACT_APP_API_URL` env variable — never hardcoded.
