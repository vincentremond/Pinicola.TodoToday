# Agent Guidelines & Repository Context

## Project Overview

**Pinicola.TodoToday** is an Eisenhower Matrix TODO application with multi-chart support, quadrant drag-and-drop management, and file-based JSON storage.

### Tech Stack
- **Backend**: .NET 11 (`net11.0`, C# 15) ASP.NET Core Minimal API (`src/Pinicola.TodoToday.Api`)
- **Orchestration**: .NET Aspire 13 (`src/Pinicola.TodoToday.AppHost`)
- **Frontend**: Angular 22 (`src/Pinicola.TodoToday.Web`) with Angular CDK drag-and-drop
- **Backend Testing**: NUnit 5, Moq (Strict), AwesomeAssertions (`tests/Pinicola.TodoToday.Api.Tests`, `tests/Pinicola.TodoToday.TestUtils`)
- **Frontend Testing & Quality**: Vitest (`npm test`), Playwright (`npm run e2e`), ESLint, Prettier
- **Contract / Schema**: OpenAPI schema in `src/openapi.json` generated to TypeScript types in `src/Pinicola.TodoToday.Web/src/app/models/api-schema.ts`

---

## Essential Commands

### Build & Restore
```pwsh
# Quick build
./build.ps1

# Or standard dotnet build
dotnet build Pinicola.TodoToday.slnx
```

### Running Tests
```pwsh
# Backend tests (all)
dotnet test Pinicola.TodoToday.slnx

# Frontend tests (single run via Vitest)
npm --prefix src/Pinicola.TodoToday.Web test
```

### Formatting, Linting & Type Checking
```pwsh
# Backend format verification
dotnet format --verify-no-changes Pinicola.TodoToday.slnx

# Backend format auto-fix
dotnet format Pinicola.TodoToday.slnx

# Frontend typecheck
npm --prefix src/Pinicola.TodoToday.Web run typecheck

# Frontend linting (ESLint + Prettier)
npm --prefix src/Pinicola.TodoToday.Web run lint

# Frontend lint auto-fix
npm --prefix src/Pinicola.TodoToday.Web run lint:fix

# Run all pre-commit hooks locally
pre-commit run --all-files
```

### OpenAPI / API Client Generation
When modifying backend endpoints or models, update or regenerate the OpenAPI schema and TypeScript definitions:
```pwsh
npm --prefix src/Pinicola.TodoToday.Web run generate:api
```

---

## Architectural Patterns & Conventions

### Architecture & Project Layering
1. **`src/Pinicola.TodoToday.Domain`**:
   - Pure domain models (`Chart`, `Quadrants`, `TodoItem`, `QuadrantType`, `TodoItemStatus`).
   - Domain storage abstractions (`IChartStorageService`).
   - Use cases business logic (`UseCases/Charts/`, `UseCases/Todos/`, registered via `builder.Services.AddUseCases()`).
2. **`src/Pinicola.TodoToday.Infrastructure`**:
   - `ChartStorageService` implementation of `IChartStorageService` with auto-upgrade of outdated documents.
   - Versioned JSON models (`Documents/V1/`, `Documents/V2/`, `Documents/V3/`).
   - Upgraders & migration pipeline (`Upgraders/V1ToV2ChartDocumentUpgrader`, `Upgraders/V2ToV3ChartDocumentUpgrader`, `ChartDocumentMigrationPipeline`).
   - Bidirectional entity-document mapping (`Mappers/ChartDocumentMapper`).
   - Registered via `builder.Services.AddInfrastructure()`.
3. **`src/Pinicola.TodoToday.Api`**:
   - Minimal API route groups live in `src/Pinicola.TodoToday.Api/Endpoints/`.
   - Route handlers delegate to use cases.
   - Swagger / OpenAPI generation via Swashbuckle.
4. **Central Package Management (CPM)**:
   - All package versions are declared in `Directory.Packages.props`.
   - Do NOT add `<PackageReference ... Version="..." />` directly in `.csproj` files; omit the `Version` attribute.

### Backend Testing Standards
1. **Strict Mocks**:
   - Always use strict mocks to avoid silent unconfigured method calls.
   - Use `Pinicola.TodoToday.TestUtils.StrictMock.For<T>()` rather than `new Mock<T>()`.
   - Explicitly setup and verify expected invocations.
2. **Assertions**:
   - Use `AwesomeAssertions` (`result.Should().Be(...)`, `.Should().NotBeNull()`).
3. **Test Structure & Naming**:
   - NUnit test fixtures: `[TestFixture]`, `[SetUp]`, `[TearDown]`, `[Test]`.
   - Test method naming: `<MethodUnderTest>_<Scenario>_<ExpectedOutcome>` (e.g., `ExecuteAsync_CreatesAndSavesNewChart`).
   - Follow Arrange / Act / Assert structure with comments.

### Frontend (Angular)
1. **Component Architecture**:
   - Angular standalone components, signals, and Angular CDK for quadrant drag-and-drop.
2. **Type Safety**:
   - Use types from `src/app/models/api-schema.ts` for all API request and response contracts.
3. **Formatting**:
   - Follow Prettier and ESLint rules. Run `npm --prefix src/Pinicola.TodoToday.Web run lint` to verify.

---

## Strict Rules for AI Agents

1. **NO AUTO COMMITS / PUSHES**:
   - NEVER execute `git commit`, `git add`, `git push`, or modifying git history automatically unless explicitly instructed by the user (see `.agents/rules/no-auto-commit.md`).
2. **VERIFY CHANGES**:
   - Always run the relevant tests (`dotnet test Pinicola.TodoToday.slnx` or `npm test`) and lint checks before declaring a task complete.
3. **MINIMAL IMPACT & PRESERVE FORMATTING**:
   - Respect `.editorconfig` and Prettier formatting rules.
   - Do not introduce unnecessary dependencies or remove existing comments/documentation without reason.
4. **NO PROPERTY DEFAULTING & VERSIONED DOCUMENT MIGRATIONS**:
   - NEVER use default property initializers (e.g., `= ImmutableList<T>.Empty` or optional `?` properties) on Domain, API, or Document models as a shortcut to avoid updating callers or tests (see `.agents/rules/no-defaulting.md`).
   - Always use `required` properties on models and update all callers, mappers, and test fixtures explicitly.
   - When persisting new fields in storage, NEVER mutate an existing document version (`V1`, `V2`, etc.); always introduce a new document version (`Documents/V{N+1}/`) and an upgrader (`V{N}ToV{N+1}ChartDocumentUpgrader`) in the migration pipeline.
