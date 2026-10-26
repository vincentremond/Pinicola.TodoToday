---
description: "No property defaulting and versioned document migration rules"
---
# No Defaulting & Document Versioning Rules

- **NEVER default properties on Domain, API, or Document models** (e.g., do NOT write `public ImmutableList<TodoItem> Inbox { get; init; } = ImmutableList<TodoItem>.Empty;` or optional `?` properties on required contracts to avoid updating callers/tests).
- Always mark model properties as `required` (`public required ... { get; init; }`) so that the compiler enforces explicit initialization everywhere, including in all use cases, mappers, and unit/E2E tests.
- **Document Schema Changes Require a New Document Version**:
  - NEVER modify an existing finalized document version (e.g., `V1`, `V2`) to add new schema fields or default values.
  - Instead, introduce a new document version directory (`Documents/V{N+1}/`) and a corresponding upgrader (`V{N}ToV{N+1}ChartDocumentUpgrader`) registered in `ChartDocumentMigrationPipeline` and `InfrastructureServiceCollectionExtensions`.
