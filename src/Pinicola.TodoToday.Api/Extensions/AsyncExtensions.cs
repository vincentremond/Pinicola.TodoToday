namespace Pinicola.TodoToday.Api.Extensions;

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
}
