namespace ShopAPI.Domain.Interfaces.Repositories;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct);

    /// <summary>
    /// Задаёт исходное значение RowVersion (xmin) для сущности: если в БД оно уже другое,
    /// EF Core выбросит DbUpdateConcurrencyException, который транслируется в 409.
    /// </summary>
    void SetOriginalRowVersion<TEntity>(TEntity entity, uint rowVersion) where TEntity : class;

    Task ExecuteInSerializableTransactionAsync(
        Func<CancellationToken, Task> operation,
        CancellationToken ct);

    Task<T> ExecuteInSerializableTransactionAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken ct);
}