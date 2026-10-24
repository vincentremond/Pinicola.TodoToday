namespace Pinicola.TodoToday.Infrastructure.Documents.V1;

public record TodoItemDocumentV1
{
    public Guid Id { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? UpdatedAt { get; init; }
    public int SortOrder { get; init; }
    public string? Title { get; init; }
    public string? Status { get; init; }
    public bool IsStarted { get; init; }
}
