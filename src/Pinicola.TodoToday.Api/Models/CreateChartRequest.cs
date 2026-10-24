namespace Pinicola.TodoToday.Api.Models;

public record CreateChartRequest
{
    public required string Name { get; init; }
}
