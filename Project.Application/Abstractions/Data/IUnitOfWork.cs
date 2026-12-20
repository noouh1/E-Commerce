namespace Project.Application.Abstractions.Data;

/// <summary>
/// Runs a command's writes as one database transaction. The commit decides the outcome: a
/// handler returns a failure response and nothing is kept.
/// </summary>
public interface IUnitOfWork
{
    Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        Func<TResult, bool> commit,
        CancellationToken cancellationToken = default);
}
