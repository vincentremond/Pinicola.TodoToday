namespace Pinicola.TodoToday.Infrastructure.Documents.V3;

public record TodoItemDocumentV3
{
    public required Guid Id { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset? UpdatedAt { get; init; }
    public required int SortOrder { get; init; }
    public required string Title { get; init; }
    public required string Status { get; init; }
    public required bool IsStarted { get; init; }
}
