using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace Pinicola.TodoToday.Api.Models;

public record Chart
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset? UpdatedAt { get; init; }
    public required Quadrants Quadrants { get; init; }
}

public record Quadrants
{
    public required ImmutableList<TodoItem> UrgentImportant { get; init; }
    public required ImmutableList<TodoItem> ImportantNotUrgent { get; init; }
    public required ImmutableList<TodoItem> UrgentNotImportant { get; init; }
    public required ImmutableList<TodoItem> NotUrgentNotImportant { get; init; }
}

public record TodoItem
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required TodoItemStatus Status { get; init; }
    public required int SortOrder { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset? UpdatedAt { get; init; }
}

[JsonConverter(typeof(JsonStringEnumConverter<TodoItemStatus>))]
public enum TodoItemStatus
{
    Active,
    Done,
    Cancelled,
    Postponed,
}

[JsonConverter(typeof(JsonStringEnumConverter<QuadrantType>))]
public enum QuadrantType
{
    UrgentImportant,
    ImportantNotUrgent,
    UrgentNotImportant,
    NotUrgentNotImportant,
}

/// <summary>
/// Lightweight summary returned when listing charts (without all items).
/// </summary>
public record ChartSummary
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset? UpdatedAt { get; init; }
    public required int ItemCount { get; init; }
}

// --- DTOs ---

public record CreateChartRequest
{
    public required string Name { get; init; }
}

public record UpdateChartRequest
{
    public required string Name { get; init; }
}

public record CreateTodoItemRequest
{
    public required string Title { get; init; }
    public required QuadrantType Quadrant { get; init; }
}

public record UpdateTodoItemRequest
{
    public string? Title { get; init; }
    public TodoItemStatus? Status { get; init; }
}

public record MoveTodoItemRequest
{
    public required QuadrantType TargetQuadrant { get; init; }
    public required int TargetIndex { get; init; }
}

public record ReorderRequest
{
    public required ImmutableList<Guid> UrgentImportant { get; init; }
    public required ImmutableList<Guid> ImportantNotUrgent { get; init; }
    public required ImmutableList<Guid> UrgentNotImportant { get; init; }
    public required ImmutableList<Guid> NotUrgentNotImportant { get; init; }
}


