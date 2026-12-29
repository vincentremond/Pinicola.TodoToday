using System.Text.Json.Serialization;

namespace Pinicola.TodoToday.Infrastructure.Documents.V4;

public record ChartDocumentV4
{
    public const int Version = 4;

    [JsonPropertyOrder(-1)]
    public int SchemaVersion { get; init; } = Version;

    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset? UpdatedAt { get; init; }
    public required bool IsReadOnly { get; init; }
    public required QuadrantsDocumentV4 Quadrants { get; init; }
}
