namespace Pinicola.TodoToday.Infrastructure.Documents.V1;

public record ChartDocumentV1
{
    public const int Version = 1;
    public int SchemaVersion => Version;

    public Guid Id { get; init; }
    public string? Name { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? UpdatedAt { get; init; }
    public bool IsReadOnly { get; init; }
    public QuadrantsDocumentV1? Quadrants { get; init; }
}
