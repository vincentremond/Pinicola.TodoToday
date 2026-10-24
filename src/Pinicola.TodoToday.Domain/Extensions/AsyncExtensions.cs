using System.Collections.Immutable;

namespace Pinicola.TodoToday.Domain.Extensions;

public static class AsyncExtensions
{
    public static async Task<TResult> MapAsync<T, TResult>(this Task<T?> task, Func<T, TResult> map, Func<TResult> onNull) where T : class
    {
        return await task switch
        {
            null => onNull(),
            var result => map(result),
        };
    }

    public static async Task<TResult> MapAsync<T, TItemResult, TResult>(
        this Task<ImmutableList<T>> immutableListTask,
        Func<T, TItemResult> mapItem,
        Func<ImmutableList<TItemResult>, TResult> mapResult
    ) where T : class
    {
        var immutableList = await immutableListTask;
        var mappedList = immutableList.ConvertAll(mapItem);
        return mapResult(mappedList);
    }
}
