using System.Text.Json.Serialization;

namespace Pinicola.TodoToday.Infrastructure.Documents.V5;

public record ChartDocumentV5
{
    public const int Version = 5;

    [JsonPropertyOrder(-1)]
    public int SchemaVersion { get; init; } = Version;

    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset? UpdatedAt { get; init; }
    public required bool IsReadOnly { get; init; }
    public required QuadrantsDocumentV5 Quadrants { get; init; }
}
