using Microsoft.Data.Sqlite;

namespace BuildBudget.Data;

public sealed partial class BudgetDatabase
{
    public const long MaxPrice = 999_999_999_999;
    public const int MaxQuantity = 9999;
    private readonly string _connectionString;
    private readonly Lazy<Task> _initialization;

    static BudgetDatabase()
    {
        SQLitePCL.raw.SetProvider(new SQLitePCL.SQLite3Provider_e_sqlite3());
    }

    public BudgetDatabase(string databasePath)
    {
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            ForeignKeys = true
        }.ToString();
        _initialization = new Lazy<Task>(() => Task.Run(Initialize));
    }

    private void Initialize()
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();
        using var command = CreateCommand(connection, Schema);
        command.Transaction = transaction;
        command.ExecuteNonQuery();
        transaction.Commit();
    }

    // SQLite ejecuta las consultas de forma síncrona. Se mantienen fuera del hilo de la interfaz.
    private async Task<T> RunAsync<T>(Func<SqliteConnection, T> operation)
    {
        await _initialization.Value.ConfigureAwait(false);
        return await Task.Run(() =>
        {
            using var connection = OpenConnection();
            return operation(connection);
        }).ConfigureAwait(false);
    }

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    private static SqliteCommand CreateCommand(
        SqliteConnection connection, string sql, params (string Name, object? Value)[] parameters)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return command;
    }

    private static List<T> Read<T>(SqliteCommand command, Func<SqliteDataReader, T> map)
    {
        using var reader = command.ExecuteReader();
        var items = new List<T>();
        while (reader.Read())
            items.Add(map(reader));
        return items;
    }

    private static int InsertId(SqliteCommand command)
    {
        command.ExecuteNonQuery();
        using var readId = CreateCommand(command.Connection!, "SELECT last_insert_rowid();");
        return checked((int)(long)readId.ExecuteScalar()!);
    }

    private static string Required(string value, string field)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, field);
        return value.Trim();
    }

    private static void ValidateMoney(long amount, long minimum, string field)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(amount, minimum, field);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(amount, MaxPrice, field);
    }
}
