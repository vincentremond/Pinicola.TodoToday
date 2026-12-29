namespace Pinicola.TodoToday.Domain.Models.Monads;

public readonly record struct None
{
    public static readonly None Value = new();
}
