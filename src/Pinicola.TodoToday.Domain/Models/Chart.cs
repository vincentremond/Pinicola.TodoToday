namespace Pinicola.TodoToday.Domain.Models;

public record Chart
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset? UpdatedAt { get; init; }
    public required bool IsReadOnly { get; init; }
    public required Quadrants Quadrants { get; init; }
}
