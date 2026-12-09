namespace BuildingBlocks.Extensions;

public static class QueryableExtensions
{
    public static async Task DeleteOrThrowAsync<T>(
        this IQueryable<T> query,
        Expression<Func<T, bool>> predicate,
        string errorMessage,
        CancellationToken cancellationToken = default) where T : class
    {
        int deletedCount = await query
            .Where(predicate)
            .ExecuteDeleteAsync(cancellationToken);

        if (deletedCount == 0)
            throw new NotFoundException(errorMessage);      
    }

    public static async Task UpdateOrThrowAsync<T>(
        this IQueryable<T> query,
        Expression<Func<T, bool>> predicate,
        Expression<Func<SetPropertyCalls<T>, SetPropertyCalls<T>>> setPropertyCalls,
        string errorMessage,
        CancellationToken cancellationToken = default) where T : class
    {
        int updatededCount = await query
            .Where(predicate)
            .ExecuteUpdateAsync(setPropertyCalls, cancellationToken);

        if (updatededCount == 0)
           throw new NotFoundException(errorMessage);
    }

    public static async Task ThrowIfExistsAsync<T>(
        this IQueryable<T> query,
        Expression<Func<T, bool>> predicate,
        string errorMessage,
        CancellationToken cancellationToken = default) where T : class
    {
        if (await query.AnyAsync(predicate, cancellationToken))        
            throw new AlreadyExistException(errorMessage);      
    }
}
