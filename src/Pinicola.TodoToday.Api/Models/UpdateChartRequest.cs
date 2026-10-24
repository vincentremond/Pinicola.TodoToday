namespace Pinicola.TodoToday.Api.Models;

public record UpdateChartRequest
{
    public required string Name { get; init; }
}
