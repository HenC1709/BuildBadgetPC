namespace BuildBudget.Data;

public sealed partial class BudgetDatabase
{
    private const string Schema = """
        CREATE TABLE IF NOT EXISTS products (
            id INTEGER PRIMARY KEY,
            name TEXT NOT NULL,
            category TEXT NOT NULL,
            model TEXT NOT NULL,
            specifications TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS stores (
            id INTEGER PRIMARY KEY,
            name TEXT NOT NULL,
            contact TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS quotes (
            id INTEGER PRIMARY KEY,
            product_id INTEGER NOT NULL REFERENCES products(id),
            store_id INTEGER NOT NULL REFERENCES stores(id),
            price INTEGER NOT NULL CHECK (price BETWEEN 1 AND 999999999999),
            quoted_at_utc_ticks INTEGER NOT NULL
        );

        CREATE INDEX IF NOT EXISTS quotes_product_date ON quotes(product_id, quoted_at_utc_ticks DESC, id DESC);

        CREATE TRIGGER IF NOT EXISTS prevent_quote_updates
        BEFORE UPDATE ON quotes BEGIN
            SELECT RAISE(ABORT, 'Las cotizaciones son registros históricos.');
        END;

        CREATE TRIGGER IF NOT EXISTS prevent_quote_deletes
        BEFORE DELETE ON quotes BEGIN
            SELECT RAISE(ABORT, 'Las cotizaciones son registros históricos.');
        END;

        CREATE TABLE IF NOT EXISTS prebuilts (
            id INTEGER PRIMARY KEY,
            name TEXT NOT NULL,
            specifications TEXT NOT NULL,
            price INTEGER NOT NULL CHECK (price BETWEEN 1 AND 999999999999)
        );

        CREATE TABLE IF NOT EXISTS budgets (
            id INTEGER PRIMARY KEY,
            name TEXT NOT NULL,
            available_limit INTEGER NOT NULL CHECK (available_limit BETWEEN 0 AND 999999999999)
        );

        CREATE TABLE IF NOT EXISTS budget_items (
            id INTEGER PRIMARY KEY,
            budget_id INTEGER NOT NULL REFERENCES budgets(id),
            quote_id INTEGER NOT NULL REFERENCES quotes(id),
            quantity INTEGER NOT NULL CHECK (quantity BETWEEN 1 AND 9999),
            actual_unit_price INTEGER CHECK (actual_unit_price BETWEEN 0 AND 999999999999)
        );

        CREATE INDEX IF NOT EXISTS budget_items_budget ON budget_items(budget_id);
        """;
}
