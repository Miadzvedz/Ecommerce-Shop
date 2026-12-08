namespace BuildingBlocks.Extensions;

public static class EFExtensions
{
    public static async Task DeleteOrThrowAsync<T>(
        this IQueryable<T> query,
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default) where T : class
    {
        int deletedCount = await query
            .Where(predicate)
            .ExecuteDeleteAsync(cancellationToken);

        if (deletedCount == 0)
            throw new NotFoundException($"{typeof(T).Name} was not found.");      
    }

    public static async Task UpdateOrThrowAsync<T>(
        this IQueryable<T> query,
        Expression<Func<T, bool>> predicate,
        Expression<Func<SetPropertyCalls<T>, SetPropertyCalls<T>>> setPropertyCalls,
        CancellationToken cancellationToken = default) where T : class
    {
        int updatededCount = await query
            .Where(predicate)
            .ExecuteUpdateAsync(setPropertyCalls, cancellationToken);

        if (updatededCount == 0)
           throw new NotFoundException($"{typeof(T).Name} was not found.");
    }
}
