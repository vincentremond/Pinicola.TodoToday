# Pinicola.TodoToday

An Eisenhower Matrix TODO application with multi-chart support, quadrant drag-and-drop management, file-based JSON storage, an ASP.NET Core Minimal API backend, and an Angular web interface.

## Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/) (or newer)
- [Node.js](https://nodejs.org/) (v18+) and `npm`

---

## How to Run the Application

### 1. Backend API (.NET Core Minimal API)

Navigate to the project root directory and run the API:

```bash
dotnet run --project src/Pinicola.TodoToday.Api
```

- **API Base URL**: `http://localhost:5000` (or the configured launch URL printed in the terminal)
- **Swagger Documentation**: Open `http://localhost:<port>/swagger` in your browser to view and interact with OpenAPI documentation.
- **Storage Location**: Data is stored as JSON files in the directory configured by `Storage:Path` in `appsettings.json` (defaults to `data`).

### 2. Frontend Web App (Angular)

Open a new terminal, navigate to the Web directory, and start the development server:

```bash
cd src/Pinicola.TodoToday.Web
npm install
npm start
```

- **Web App URL**: Open `http://localhost:4200` in your browser.

---

## Running Tests

To run all backend unit and integration tests (NUnit + Moq + FluentAssertions):

```bash
dotnet test Pinicola.TodoToday.slnx
```

To run frontend tests:

```bash
cd src/Pinicola.TodoToday.Web
npm test
```

---

## Linting & Pre-commit

The repository uses [`pre-commit`](https://pre-commit.com/) to automatically lint all sources and run unit tests prior to commits.

Install the git hook (if setting up on a new machine):

```bash
pre-commit install
```

Run all checks manually:

```bash
pre-commit run --all-files
```

Individual checks:
- **Backend linting**: `dotnet format --verify-no-changes Pinicola.TodoToday.slnx`
- **Frontend linting (ESLint + Prettier)**: `npm --prefix src/Pinicola.TodoToday.Web run lint`
- **Frontend type-check**: `npm --prefix src/Pinicola.TodoToday.Web run typecheck`
- **Backend tests**: `dotnet test Pinicola.TodoToday.slnx`
- **Frontend tests**: `npm --prefix src/Pinicola.TodoToday.Web test`

---

## TODO

- [x] Moq strict with helper methods
- [x] Add interfaces for UseCases
- [ ] Simplify tests for EndPoints
- [x] Move tests to /tests/ folder
