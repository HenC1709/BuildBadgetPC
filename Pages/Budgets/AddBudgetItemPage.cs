using System.Globalization;
using BuildBudget.Data;
using BuildBudget.Pages.Catalog;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Budgets;

internal sealed class AddBudgetItemPage : Screen
{
    private static readonly CultureInfo Colombia = CultureInfo.GetCultureInfo("es-CO");
    private readonly BudgetDatabase _database;
    private readonly int _budgetId;
    private readonly Entry _search = Design.Entry("Busca por nombre, categoría o modelo");
    private readonly Picker _product = Design.Picker("Elige un producto");
    private readonly Picker _quote = Design.Picker("Elige una cotización");
    private readonly Entry _quantity = Design.Entry("1", Keyboard.Numeric);
    private readonly Label _hint = Design.Note("Elige un producto para consultar sus cotizaciones.");
    private readonly Label _itemTotal = Design.Section("");
    private readonly Button _save;
    private readonly Button _newQuote;
    private List<Product> _products = [];
    private List<Product> _shownProducts = [];
    private List<Quote> _quotes = [];
    private Quote? _newQuoteToSelect;
    private int? _quoteToRestore;
    private int _selectionVersion;

    public AddBudgetItemPage(BudgetDatabase database, int budgetId) : base("Agregar componente")
    {
        _database = database;
        _budgetId = budgetId;
        _quantity.Text = "1";
        _quote.IsEnabled = false;
        _save = Design.Primary("Agregar al presupuesto", SaveAsync);
        _save.IsEnabled = false;
        _newQuote = Design.Quiet("Nueva cotización",
            () => Navigation.PushAsync(new QuoteFormPage(_database, SelectedProduct(),
                quote => _newQuoteToSelect = quote)));
        _newQuote.IsVisible = false;
        _itemTotal.IsVisible = false;

        _search.TextChanged += (_, _) => FilterProducts();
        _product.SelectedIndexChanged += async (_, _) => await LoadQuotesAsync();
        _quote.SelectedIndexChanged += (_, _) => UpdateTotal();
        _quantity.TextChanged += (_, _) => UpdateTotal();

        Content = Design.Form(_save, Design.Card(
            Design.Field("Buscar producto", _search),
            Design.Field("Producto", _product),
            Design.Field("Cotización", _quote),
            _hint,
            _newQuote,
            Design.Divider(),
            Design.Field("Cantidad de unidades", _quantity),
            _itemTotal));
    }

    protected override async Task LoadAsync()
    {
        _products = await _database.GetProductsAsync();
        _search.IsEnabled = _products.Count > 0;
        if (_newQuoteToSelect is not null && !string.IsNullOrEmpty(_search.Text))
        {
            _search.Text = string.Empty;
            return;
        }

        FilterProducts();
    }

    private void FilterProducts()
    {
        var term = _search.Text?.Trim() ?? string.Empty;
        var selectedProductId = _newQuoteToSelect?.ProductId ?? SelectedProduct()?.Id;
        _quoteToRestore = _newQuoteToSelect?.Id ?? SelectedQuote()?.Id;
        _newQuoteToSelect = null;
        _product.SelectedIndex = -1;
        _shownProducts = _products.Where(product =>
            term.Length == 0 || Matches(product.Name, term) || Matches(product.Model, term) || Matches(product.Category, term))
            .ToList();
        _product.ItemsSource = _shownProducts.Select(product =>
            string.IsNullOrWhiteSpace(product.Model) ? product.Name : $"{product.Name} · {product.Model}").ToList();
        _product.IsEnabled = _shownProducts.Count > 0;
        _newQuote.IsVisible = _products.Count == 0;
        _hint.Text = _shownProducts.Count > 0 ? "Elige un producto para consultar sus cotizaciones."
            : _products.Count == 0 ? "Primero registra un producto y su cotización."
            : "No hay productos que coincidan con la búsqueda.";

        var match = _shownProducts.FindIndex(product => product.Id == selectedProductId);
        _product.SelectedIndex = match < 0 && _shownProducts.Count == 1 ? 0 : match;
    }

    private static bool Matches(string value, string term) => Colombia.CompareInfo.IndexOf(value, term,
        CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;

    private async Task LoadQuotesAsync()
    {
        var version = ++_selectionVersion;
        _quote.ItemsSource = null;
        _quote.IsEnabled = false;
        _save.IsEnabled = false;
        _itemTotal.IsVisible = false;
        _quotes = [];
        _newQuote.IsVisible = false;
        _hint.IsVisible = true;
        _hint.Text = "Elige un producto para consultar sus cotizaciones.";
        var product = SelectedProduct();
        if (product is null)
            return;

        var quoteToRestore = _quoteToRestore;
        _quoteToRestore = null;
        _hint.Text = "Consultando cotizaciones…";
        try
        {
            var quotes = await _database.GetQuotesAsync(product.Id);
            if (version != _selectionVersion)
                return;

            _quotes = quotes;
            _quote.ItemsSource = _quotes.Select(QuoteLabel).ToList();
            _quote.IsEnabled = quotes.Count > 0;
            _newQuote.IsVisible = true;
            _hint.IsVisible = quotes.Count == 0;
            _hint.Text = "Aún no hay cotizaciones para este producto.";
            var match = quotes.FindIndex(quote => quote.Id == quoteToRestore);
            _quote.SelectedIndex = match < 0 && quotes.Count == 1 ? 0 : match;
        }
        catch (Exception error)
        {
            System.Diagnostics.Debug.WriteLine(error);
            if (version == _selectionVersion)
                _hint.Text = "No se pudieron cargar las cotizaciones. Vuelve a elegir el producto.";
        }
    }

    private Product? SelectedProduct() => _product.SelectedIndex >= 0 && _product.SelectedIndex < _shownProducts.Count
        ? _shownProducts[_product.SelectedIndex] : null;

    private Quote? SelectedQuote() => _quote.SelectedIndex >= 0 && _quote.SelectedIndex < _quotes.Count
        ? _quotes[_quote.SelectedIndex] : null;

    private static string QuoteLabel(Quote quote)
    {
        var date = quote.QuotedAt.ToLocalTime().ToString("dd/MM/yy HH:mm", Colombia);
        return $"{quote.StoreName} · {Design.Cop(quote.Price)} · {date}";
    }

    private void UpdateTotal()
    {
        var quote = SelectedQuote();
        _save.IsEnabled = quote is not null;
        _itemTotal.IsVisible = false;
        if (quote is null || !TryQuantity(out var quantity))
            return;

        _itemTotal.IsVisible = true;
        _itemTotal.Text = $"Total cotizado · {Design.Cop((decimal)quote.Price * quantity)}";
    }

    private bool TryQuantity(out int quantity) =>
        int.TryParse(_quantity.Text, out quantity) && quantity is >= 1 and <= BudgetDatabase.MaxQuantity;

    private async Task SaveAsync()
    {
        var quote = SelectedQuote();
        if (quote is null)
        {
            await ShowErrorAsync("Elige la cotización que quieres usar.");
            return;
        }

        if (!TryQuantity(out var quantity))
        {
            await ShowErrorAsync($"Escribe una cantidad entre 1 y {BudgetDatabase.MaxQuantity}.");
            return;
        }

        await _database.AddBudgetItemAsync(_budgetId, quote.Id, quantity);
        await Navigation.PopAsync();
    }
}
