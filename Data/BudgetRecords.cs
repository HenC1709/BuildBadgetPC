namespace BuildBudget.Data;

public record Product(int Id, string Name, string Category, string Model, string Specifications);

public record Store(int Id, string Name, string Contact);

public record Quote(
    int Id, int ProductId, int StoreId, string StoreName, long Price, DateTimeOffset QuotedAt);

public record Prebuilt(int Id, string Name, string Specifications, long Price);

public record Budget(int Id, string Name, long Limit);

public record BudgetItem(
    int Id, int QuoteId, string ProductName, string StoreName, long QuotedPrice, int Quantity,
    long? ActualUnitPrice)
{
    public bool IsPurchased => ActualUnitPrice.HasValue;
    public long QuotedTotal => QuotedPrice * Quantity;
    public long? ActualTotal => ActualUnitPrice * Quantity;
}
