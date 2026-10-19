using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Infrastructure.Persistence;

namespace ShopAPI.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private const int MaxRetryAttempts = 3;

    private readonly ShopDbContext _context;

    public UnitOfWork(ShopDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void SetOriginalRowVersion<TEntity>(TEntity entity, uint rowVersion) where TEntity : class
    {
        _context.Entry(entity).Property("RowVersion").OriginalValue = rowVersion;
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct)
    {
        try
        {
            return await _context.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            // Единая точка трансляции ошибок БД: работает и для API, и для Razor Pages,
            // поэтому ConflictException из DbUpdateConcurrencyException доходит до формы.
            // Если транслятор вернул тот же экземпляр (например, 40001) — пробрасываем
            // исходное исключение, чтобы retry-цикл ниже увидел PostgresException.
            var translated = PostgresExceptionTranslator.Translate(ex);

            if (!ReferenceEquals(translated, ex))
                throw translated;

            throw;
        }
    }

    public async Task ExecuteInSerializableTransactionAsync(
        Func<CancellationToken, Task> operation,
        CancellationToken ct)
    {
        await ExecuteInSerializableTransactionAsync(async innerCt =>
        {
            await operation(innerCt);
            return true;
        }, ct);
    }

    public async Task<T> ExecuteInSerializableTransactionAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken ct)
    {
        for (int attempt = 1; attempt <= MaxRetryAttempts; attempt++)
        {
            await using var transaction = await _context.Database
                .BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);

            try
            {
                var result = await operation(ct);
                await transaction.CommitAsync(ct);
                return result;
            }
            catch (Exception ex) when (IsSerializationFailure(ex))
            {
                await SafeRollbackAsync(transaction, ct);

                if (attempt < MaxRetryAttempts)
                {
                    await Task.Delay(GetBackoffDelay(attempt), ct);
                    continue;
                }

                throw new TechnicalException(
                    "Не удалось выполнить операцию из-за параллельного изменения. Попробуйте ещё раз.",
                    "Common.ConcurrencyConflict");
            }
            catch
            {
                await SafeRollbackAsync(transaction, ct);
                throw;
            }
        }

        throw new InvalidOperationException("Unreachable code");
    }

    private static bool IsSerializationFailure(Exception ex)
    {
        if (ex is DbUpdateException dbUpdate && dbUpdate.InnerException is PostgresException pg)
            return pg.SqlState == "40001";

        if (ex is PostgresException directPg)
            return directPg.SqlState == "40001";

        return false;
    }

    private static async Task SafeRollbackAsync(IDbContextTransaction transaction, CancellationToken ct)
    {
        try
        {
            await transaction.RollbackAsync(ct);
        }
        catch
        {

        }
    }

    private static TimeSpan GetBackoffDelay(int attempt)
    {
        return TimeSpan.FromMilliseconds(50 * Math.Pow(2, attempt - 1));
    }
}