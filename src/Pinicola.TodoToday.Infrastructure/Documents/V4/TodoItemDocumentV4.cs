namespace Pinicola.TodoToday.Infrastructure.Documents.V4;

public record TodoItemDocumentV4
{
    public required Guid Id { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset? UpdatedAt { get; init; }
    public required int SortOrder { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required DateOnly? DueDate { get; init; }
    public required string Status { get; init; }
    public required bool IsStarted { get; init; }
}
