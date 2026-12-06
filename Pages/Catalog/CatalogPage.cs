using System.Globalization;
using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Catalog;

public sealed class CatalogPage : Screen
{
    private static readonly CompareInfo Spanish = CultureInfo.GetCultureInfo("es-CO").CompareInfo;
    private readonly BudgetDatabase _db;
    private readonly SearchBar _search = new()
    {
        Placeholder = "Nombre, modelo o categoría",
        PlaceholderColor = Design.Muted,
        TextColor = Design.Ink,
        CancelButtonColor = Design.Accent,
        BackgroundColor = Design.Surface,
        MinimumHeightRequest = 52,
        FontSize = 15
    };
    private readonly VerticalStackLayout _results = Design.Stack();
    private readonly Label _count = Design.Field("");
    private readonly Grid _actions = new() { ColumnSpacing = 10 };
    private readonly Border _searchSurface;
    private List<Product> _products = [];

    public CatalogPage(BudgetDatabase db) : base("Productos")
    {
        _db = db;
        _search.TextChanged += (_, _) => ShowProducts();
        _search.SearchButtonPressed += (_, _) => _search.Unfocus();
        SemanticProperties.SetDescription(_search, "Buscar productos");

        _searchSurface = Design.Card(_search);
        _searchSurface.Padding = new Thickness(6, 0);
        _searchSurface.IsVisible = false;

        _actions.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        _actions.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        _actions.Add(Design.Primary("Nueva cotización", () => OpenAsync(new QuoteFormPage(_db))), 0);
        _actions.Add(Design.Secondary("Nuevo producto", OpenProductFormAsync), 1);
        _actions.IsVisible = false;

        Content = Design.Body(
            Design.Header("Productos"),
            _actions,
            _searchSurface,
            _results);
    }

    protected override async Task LoadAsync()
    {
        _products = await _db.GetProductsAsync();
        _searchSurface.IsVisible = _products.Count > 0;
        _actions.IsVisible = _products.Count > 0;
        ShowProducts();
    }

    private void ShowProducts()
    {
        var text = _search.Text?.Trim() ?? "";
        var matches = _products.Where(product =>
            Matches(product.Name, text) || Matches(product.Category, text) || Matches(product.Model, text))
            .ToList();

        _results.Clear();
        if (_products.Count == 0)
        {
            _results.Add(Design.Empty("Tu catálogo está vacío",
                "Registra un producto para empezar a comparar precios.",
                Design.Primary("Agregar producto", OpenProductFormAsync)));
            return;
        }

        if (matches.Count == 0)
        {
            _results.Add(Design.Empty("Sin coincidencias", "Prueba con otro nombre, modelo o categoría.",
                Design.Quiet("Limpiar búsqueda", () =>
                {
                    _search.Text = string.Empty;
                    _search.Focus();
                    return Task.CompletedTask;
                })));
            return;
        }

        _count.Text = matches.Count == 1 ? "1 producto" : $"{matches.Count} productos";
        _results.Add(_count);
        foreach (var product in matches)
        {
            var metadata = string.Join(" · ", new[] { product.Category, product.Model }
                .Where(value => !string.IsNullOrWhiteSpace(value)));
            _results.Add(Design.Row(product.Name, metadata, () => OpenAsync(new ProductDetailPage(_db, product))));
        }
    }

    private Task OpenProductFormAsync() => OpenAsync(new ProductFormPage(_db));

    private Task OpenAsync(ContentPage page)
    {
        _search.Unfocus();
        return Navigation.PushAsync(page);
    }

    private static bool Matches(string value, string query) =>
        Spanish.IndexOf(value, query, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
}
