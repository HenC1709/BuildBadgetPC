using System.Globalization;
using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Catalog;

internal sealed class ProductDetailPage : Screen
{
    private static readonly CultureInfo Spanish = CultureInfo.GetCultureInfo("es-CO");
    private readonly BudgetDatabase _db;
    private readonly Product _product;
    private readonly VerticalStackLayout _comparison = Design.Stack();
    private readonly VerticalStackLayout _history = Design.Stack();

    public ProductDetailPage(BudgetDatabase db, Product product) : base("Detalle del producto")
    {
        _db = db;
        _product = product;

        var categoryAndModel = string.Join(" · ", new[] { product.Category, product.Model }
            .Where(value => !string.IsNullOrWhiteSpace(value)));
        var summary = Design.Stack(Design.Heading(product.Name), Design.Note(categoryAndModel));
        if (!string.IsNullOrWhiteSpace(product.Specifications))
            summary.Add(Design.Text(product.Specifications));

        Content = Design.Body(
            summary,
            Design.Primary("Agregar cotización", () => Navigation.PushAsync(new QuoteFormPage(_db, _product))),
            _comparison,
            _history);
    }

    protected override async Task LoadAsync()
    {
        var history = await _db.GetQuotesAsync(_product.Id);
        var latestByStore = history
            .GroupBy(quote => quote.StoreId)
            .Select(group => group.First())
            .OrderBy(quote => quote.Price)
            .ThenBy(quote => quote.StoreName, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        _comparison.Clear();
        _comparison.Add(Design.Section("Comparar tiendas"));
        _history.Clear();

        if (history.Count == 0)
        {
            _comparison.Add(Design.Card(Design.Text("Aún no hay cotizaciones para este producto.")));
            return;
        }

        _comparison.Add(Design.Note("Último precio registrado en cada tienda."));
        foreach (var quote in latestByStore)
            _comparison.Add(QuoteCard(quote, latestByStore.Count > 1 && quote.Price == latestByStore[0].Price));

        _history.Add(Design.Section("Historial de cotizaciones"));
        foreach (var quote in history)
            _history.Add(QuoteCard(quote));
    }

    private static Border QuoteCard(Quote quote, bool isLowest = false)
    {
        var price = Design.Text(Design.Cop(quote.Price));
        price.FontAttributes = FontAttributes.Bold;
        if (isLowest)
            price.TextColor = Design.Success;

        var time = quote.QuotedAt.ToLocalTime().ToString("d MMM yyyy · HH:mm:ss", Spanish);
        var layout = new Grid { ColumnSpacing = 12 };
        layout.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1, GridUnitType.Star)));
        layout.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        layout.Add(Design.Stack(Design.Field(quote.StoreName), Design.Note(time)), 0);
        layout.Add(price, 1);
        if (isLowest)
            SemanticProperties.SetDescription(price, $"Menor precio, {price.Text}");

        return Design.Card(layout);
    }
}
