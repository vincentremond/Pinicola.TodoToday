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

## TODO

- [ ] Moq strict with helper methods
- [ ] Add interfaces for UseCases
- [ ] Simplify tests for EndPoints
- [ ] Move tests to /tests/ folder
