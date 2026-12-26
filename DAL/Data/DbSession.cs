using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL;

// One scoped connection keeps all repositories in the same transaction.
public sealed class DbSession(string connectionString) : IAsyncDisposable
{
    private readonly SqlConnection db = new(connectionString);
    private SqlTransaction? tx;
    public ValueTask DisposeAsync() => db.DisposeAsync();

    public async Task<T> Write<T>(Func<Task<T>> action)
    {
        if (db.State != ConnectionState.Open) await db.OpenAsync();
        await using var transaction = (SqlTransaction)await db.BeginTransactionAsync();
        tx = transaction;
        try
        {
            var value = await action();
            await transaction.CommitAsync();
            return value;
        }
        finally { tx = null; } // Disposal rolls back when action/commit fails.
    }

    internal Task<T?> One<T>(string sql, object? args = null) =>
        db.QuerySingleOrDefaultAsync<T>(sql, args, tx);
    internal Task<IEnumerable<T>> Rows<T>(string sql, object? args = null) =>
        db.QueryAsync<T>(sql, args, tx);
    internal Task<int> Add(string sql, object args) => db.QuerySingleAsync<int>(sql, args, tx);
    internal Task<int> Run(string sql, object args) => db.ExecuteAsync(sql, args, tx);


    internal bool InTransaction => tx != null;
    internal Task<SqlMapper.GridReader> Multiple(string sql, object args) =>
        db.QueryMultipleAsync(sql, args, tx);
}
