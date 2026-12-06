namespace BuildBudget.Data;

public sealed partial class BudgetDatabase
{
    public Task<List<Budget>> GetBudgetsAsync() => RunAsync(connection =>
    {
        using var command = CreateCommand(connection,
            "SELECT id, name, available_limit FROM budgets ORDER BY id DESC;");
        return Read(command, row => new Budget(row.GetInt32(0), row.GetString(1), row.GetInt64(2)));
    });

    public Task<Budget?> GetBudgetAsync(int budgetId) => RunAsync(connection =>
    {
        using var command = CreateCommand(connection, """
            SELECT id, name, available_limit FROM budgets WHERE id = $budgetId;
            """, ("$budgetId", budgetId));
        using var row = command.ExecuteReader();
        return row.Read() ? new Budget(row.GetInt32(0), row.GetString(1), row.GetInt64(2)) : null;
    });

    public Task<Budget> AddBudgetAsync(string name, long limit)
    {
        name = Required(name, nameof(name));
        ValidateMoney(limit, 0, nameof(limit));
        return RunAsync(connection =>
        {
            using var command = CreateCommand(connection, """
                INSERT INTO budgets (name, available_limit) VALUES ($name, $limit);
                """, ("$name", name), ("$limit", limit));
            return new Budget(InsertId(command), name, limit);
        });
    }

    public Task UpdateBudgetLimitAsync(int budgetId, long limit)
    {
        ValidateMoney(limit, 0, nameof(limit));
        return RunAsync(connection =>
        {
            using var command = CreateCommand(connection, """
                UPDATE budgets SET available_limit = $limit WHERE id = $budgetId;
                """, ("$limit", limit), ("$budgetId", budgetId));
            return command.ExecuteNonQuery();
        });
    }

    public Task<List<BudgetItem>> GetBudgetItemsAsync(int budgetId) => RunAsync(connection =>
    {
        using var command = CreateCommand(connection, """
            SELECT i.id, i.quote_id, p.name, s.name, q.price, i.quantity, i.actual_unit_price
            FROM budget_items i
            JOIN quotes q ON q.id = i.quote_id
            JOIN products p ON p.id = q.product_id
            JOIN stores s ON s.id = q.store_id
            WHERE i.budget_id = $budgetId
            ORDER BY i.id;
            """, ("$budgetId", budgetId));
        return Read(command, row => new BudgetItem(
            row.GetInt32(0), row.GetInt32(1), row.GetString(2), row.GetString(3), row.GetInt64(4),
            row.GetInt32(5), row.IsDBNull(6) ? null : row.GetInt64(6)));
    });

    public Task AddBudgetItemAsync(int budgetId, int quoteId, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(quantity, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(quantity, MaxQuantity);
        return RunAsync(connection =>
        {
            using var command = CreateCommand(connection, """
                INSERT INTO budget_items (budget_id, quote_id, quantity)
                VALUES ($budgetId, $quoteId, $quantity);
                """, ("$budgetId", budgetId), ("$quoteId", quoteId), ("$quantity", quantity));
            return command.ExecuteNonQuery();
        });
    }

    public Task SetPurchaseAsync(int budgetItemId, long? actualUnitPrice)
    {
        if (actualUnitPrice.HasValue)
            ValidateMoney(actualUnitPrice.Value, 0, nameof(actualUnitPrice));

        return RunAsync(connection =>
        {
            using var command = CreateCommand(connection, """
                UPDATE budget_items SET actual_unit_price = $actual WHERE id = $itemId;
                """, ("$actual", actualUnitPrice), ("$itemId", budgetItemId));
            return command.ExecuteNonQuery();
        });
    }

    public Task RemoveBudgetItemAsync(int budgetItemId) => RunAsync(connection =>
    {
        using var command = CreateCommand(connection,
            "DELETE FROM budget_items WHERE id = $itemId;", ("$itemId", budgetItemId));
        return command.ExecuteNonQuery();
    });
}
