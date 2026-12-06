using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Catalog;

internal sealed class ProductDetailPage : Screen
{
    private readonly BudgetDatabase _db;
    private readonly Product _product;
    private readonly VerticalStackLayout _quotes = Design.Stack();

    public ProductDetailPage(BudgetDatabase db, Product product) : base("Detalle del producto")
    {
        _db = db;
        _product = product;
        _quotes.Spacing = 14;

        var metadata = string.Join(" · ", new[] { product.Category, product.Model }
            .Where(value => !string.IsNullOrWhiteSpace(value)));
        var summary = Design.Header(product.Name, metadata);
        if (!string.IsNullOrWhiteSpace(product.Specifications))
        {
            var specifications = Design.Text(product.Specifications);
            specifications.Margin = new Thickness(0, 4, 0, 0);
            summary.Add(specifications);
        }

        Content = Design.Body(
            summary,
            Design.Primary("Nueva cotización", () => Navigation.PushAsync(new QuoteFormPage(_db, _product))),
            _quotes);
    }

    protected override async Task LoadAsync()
    {
        var history = await _db.GetQuotesAsync(_product.Id);
        _quotes.Clear();

        if (history.Count == 0)
        {
            _quotes.Add(Design.Empty("Aún no hay cotizaciones", "Registra un precio para iniciar el historial."));
            return;
        }

        var pricesByStore = history.GroupBy(quote => quote.StoreId)
            .Select(group => group.First())
            .OrderBy(quote => quote.Price)
            .ThenBy(quote => quote.StoreName, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        var count = history.Count == 1 ? "1 cotización" : $"{history.Count} cotizaciones";
        _quotes.Add(Design.Row("Historial de precios", count,
            () => Navigation.PushAsync(new QuoteHistoryPage(_db, _product))));
        _quotes.Add(Design.Stack(Design.Section("Precios por tienda"), Design.Note("Última cotización de cada tienda")));
        _quotes.Add(QuoteList.Build(pricesByStore, pricesByStore.Count > 1 ? pricesByStore[0].Price : null));
    }
}
