namespace BuildBudget.Data;

public sealed partial class BudgetDatabase
{
    public Task<List<Product>> GetProductsAsync() => RunAsync(connection =>
    {
        using var command = CreateCommand(connection, """
            SELECT id, name, category, model, specifications FROM products ORDER BY name COLLATE NOCASE, id;
            """);
        return Read(command, row => new Product(
            row.GetInt32(0), row.GetString(1), row.GetString(2), row.GetString(3), row.GetString(4)));
    });

    public Task<Product> AddProductAsync(string name, string category, string model, string specifications)
    {
        name = Required(name, nameof(name));
        category = Required(category, nameof(category));
        model = model.Trim();
        specifications = specifications.Trim();
        return RunAsync(connection =>
        {
            using var command = CreateCommand(connection, """
                INSERT INTO products (name, category, model, specifications)
                VALUES ($name, $category, $model, $specifications);
                """, ("$name", name), ("$category", category), ("$model", model), ("$specifications", specifications));
            return new Product(InsertId(command), name, category, model, specifications);
        });
    }

    public Task<List<Store>> GetStoresAsync() => RunAsync(connection =>
    {
        using var command = CreateCommand(connection, """
            SELECT id, name, contact FROM stores ORDER BY name COLLATE NOCASE, id;
            """);
        return Read(command, row => new Store(row.GetInt32(0), row.GetString(1), row.GetString(2)));
    });

    public Task<Store> AddStoreAsync(string name, string contact)
    {
        name = Required(name, nameof(name));
        contact = contact.Trim();
        return RunAsync(connection =>
        {
            using var command = CreateCommand(connection, """
                INSERT INTO stores (name, contact) VALUES ($name, $contact);
                """, ("$name", name), ("$contact", contact));
            return new Store(InsertId(command), name, contact);
        });
    }

    public Task<List<Quote>> GetQuotesAsync(int productId) => RunAsync(connection =>
    {
        using var command = CreateCommand(connection, """
            SELECT q.id, q.product_id, q.store_id, s.name, q.price, q.quoted_at_utc_ticks
            FROM quotes q JOIN stores s ON s.id = q.store_id
            WHERE q.product_id = $productId
            ORDER BY q.quoted_at_utc_ticks DESC, q.id DESC;
            """, ("$productId", productId));
        return Read(command, row => new Quote(
            row.GetInt32(0), row.GetInt32(1), row.GetInt32(2), row.GetString(3), row.GetInt64(4),
            new DateTimeOffset(row.GetInt64(5), TimeSpan.Zero)));
    });

    public Task<Quote> AddQuoteAsync(int productId, int storeId, long price)
    {
        ValidateMoney(price, 1, nameof(price));
        return RunAsync(connection =>
        {
            using var readStore = CreateCommand(connection,
                "SELECT name FROM stores WHERE id = $storeId;", ("$storeId", storeId));
            var storeName = readStore.ExecuteScalar() as string
                ?? throw new InvalidOperationException("La tienda seleccionada ya no existe.");
            var quotedAt = DateTimeOffset.UtcNow;
            using var command = CreateCommand(connection, """
                INSERT INTO quotes (product_id, store_id, price, quoted_at_utc_ticks)
                VALUES ($productId, $storeId, $price, $time);
                """, ("$productId", productId), ("$storeId", storeId), ("$price", price), ("$time", quotedAt.UtcTicks));
            return new Quote(InsertId(command), productId, storeId, storeName, price, quotedAt);
        });
    }

    public Task<List<Prebuilt>> GetPrebuiltsAsync() => RunAsync(connection =>
    {
        using var command = CreateCommand(connection, """
            SELECT id, name, specifications, price FROM prebuilts ORDER BY price, id;
            """);
        return Read(command, row => new Prebuilt(row.GetInt32(0), row.GetString(1), row.GetString(2), row.GetInt64(3)));
    });

    public Task<Prebuilt> AddPrebuiltAsync(string name, string specifications, long price)
    {
        name = Required(name, nameof(name));
        specifications = specifications.Trim();
        ValidateMoney(price, 1, nameof(price));
        return RunAsync(connection =>
        {
            using var command = CreateCommand(connection, """
                INSERT INTO prebuilts (name, specifications, price)
                VALUES ($name, $specifications, $price);
                """, ("$name", name), ("$specifications", specifications), ("$price", price));
            return new Prebuilt(InsertId(command), name, specifications, price);
        });
    }
}
