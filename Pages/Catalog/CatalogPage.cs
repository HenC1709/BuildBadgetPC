using System.Globalization;
using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Catalog;

public sealed class CatalogPage : Screen
{
    private static readonly CompareInfo Spanish = CultureInfo.GetCultureInfo("es-CO").CompareInfo;
    private readonly BudgetDatabase _db;
    private readonly Entry _search = Design.Entry("Buscar un producto");
    private readonly VerticalStackLayout _results = Design.Stack();
    private List<Product> _products = [];

    public CatalogPage(BudgetDatabase db) : base("Productos")
    {
        _db = db;
        _search.ReturnType = ReturnType.Search;
        _search.ClearButtonVisibility = ClearButtonVisibility.WhileEditing;
        _search.TextChanged += (_, _) => ShowProducts();

        var actions = new Grid { ColumnSpacing = 10 };
        actions.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1, GridUnitType.Star)));
        actions.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1, GridUnitType.Star)));
        actions.Add(Design.Primary("Cotizar", () => Navigation.PushAsync(new QuoteFormPage(_db))), 0);
        actions.Add(Design.Secondary("Nuevo producto",
            () => Navigation.PushAsync(new ProductFormPage(_db))), 1);

        Content = Design.Body(
            Design.Heading("Productos"),
            actions,
            _search,
            _results);
    }

    protected override async Task LoadAsync()
    {
        _products = await _db.GetProductsAsync();
        ShowProducts();
    }

    private void ShowProducts()
    {
        var text = _search.Text?.Trim() ?? "";
        var matches = _products.Where(product =>
            Matches(product.Name, text) || Matches(product.Category, text) || Matches(product.Model, text))
            .ToList();

        _results.Clear();
        if (matches.Count == 0)
        {
            _results.Add(Design.Card(Design.Text(_products.Count == 0
                ? "Agrega un producto para guardar y comparar sus precios."
                : "No hay productos que coincidan con la búsqueda.")));
            return;
        }

        foreach (var product in matches)
        {
            var metadata = string.Join(" · ", new[] { product.Category, product.Model }
                .Where(value => !string.IsNullOrWhiteSpace(value)));
            var open = Design.Secondary("Ver precios",
                () => Navigation.PushAsync(new ProductDetailPage(_db, product)));
            open.HorizontalOptions = LayoutOptions.Start;
            SemanticProperties.SetDescription(open, $"Ver precios de {product.Name}");
            _results.Add(Design.Card(Design.Section(product.Name), Design.Note(metadata), open));
        }
    }

    private static bool Matches(string value, string query) =>
        Spanish.IndexOf(value, query, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
}
