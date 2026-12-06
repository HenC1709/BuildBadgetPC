using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Catalog;

public sealed class QuoteFormPage : Screen
{
    private readonly BudgetDatabase _db;
    private readonly Action<Quote>? _onSaved;
    private readonly Picker _products = Design.Picker("Selecciona un producto");
    private readonly Picker _stores = Design.Picker("Selecciona una tienda");
    private readonly Entry _price = Design.Entry("Ej. 450.000", Keyboard.Numeric);
    private readonly Label _productError = CatalogForm.Error();
    private readonly Label _storeError = CatalogForm.Error();
    private readonly Label _priceError = CatalogForm.Error();
    private int? _productToSelect;
    private int? _storeToSelect;

    public QuoteFormPage(BudgetDatabase db, Product? product = null, Action<Quote>? onSaved = null)
        : base("Nueva cotización")
    {
        _db = db;
        _onSaved = onSaved;
        _productToSelect = product?.Id;
        _products.ItemDisplayBinding = Binding.Create(static (ProductOption option) => option.DisplayName);
        _stores.ItemDisplayBinding = Binding.Create(static (Store store) => store.Name);
        _products.SelectedIndexChanged += (_, _) => _productError.IsVisible = false;
        _stores.SelectedIndexChanged += (_, _) => _storeError.IsVisible = false;
        _price.TextChanged += (_, _) => _priceError.IsVisible = false;
        _price.ReturnType = ReturnType.Done;

        var addProduct = Design.Quiet("Nuevo producto", () => Navigation.PushAsync(
            new ProductFormPage(_db, saved => _productToSelect = saved.Id)));
        var addStore = Design.Quiet("Nueva tienda", () => Navigation.PushAsync(
            new StoreFormPage(_db, saved => _storeToSelect = saved.Id)));

        Content = Design.Form(Design.Primary("Guardar cotización", SaveAsync),
            Design.Card(
                FieldHeader("Producto", addProduct), Design.Input(_products, "Producto"), _productError,
                Design.Divider(),
                FieldHeader("Tienda", addStore), Design.Input(_stores, "Tienda"), _storeError),
            Design.Card(Design.Field("Precio en COP", _price), _priceError),
            Design.Note("La fecha y la hora se registran automáticamente."));
    }

    protected override async Task LoadAsync()
    {
        var products = await _db.GetProductsAsync();
        var stores = await _db.GetStoresAsync();
        var productId = _productToSelect ?? (_products.SelectedItem as ProductOption)?.Product.Id;
        var storeId = _storeToSelect ?? (_stores.SelectedItem as Store)?.Id;

        var options = products.Select(product => new ProductOption(product, ProductName(product))).ToList();
        _products.ItemsSource = options;
        _products.SelectedItem = options.Find(option => option.Product.Id == productId)
            ?? (options.Count == 1 ? options[0] : null);
        _stores.ItemsSource = stores;
        _stores.SelectedItem = stores.Find(store => store.Id == storeId)
            ?? (stores.Count == 1 ? stores[0] : null);
        _productToSelect = null;
        _storeToSelect = null;
    }

    private async Task SaveAsync()
    {
        var product = _products.SelectedItem as ProductOption;
        var store = _stores.SelectedItem as Store;
        var validPrice = Design.TryCop(_price.Text, out var price) && price > 0;

        CatalogForm.Show(_productError, product is null ? "Selecciona o registra un producto." : null);
        CatalogForm.Show(_storeError, store is null ? "Selecciona o registra una tienda." : null);
        CatalogForm.Show(_priceError, validPrice ? null : "Ingresa un valor mayor a cero en pesos colombianos.");
        if (product is null || store is null || !validPrice)
        {
            CatalogForm.AnnounceFirstError(_productError, _storeError, _priceError);
            if (product is not null && store is not null)
                _price.Focus();
            return;
        }

        _price.Unfocus();
        var saved = await _db.AddQuoteAsync(product.Product.Id, store.Id, price);
        _onSaved?.Invoke(saved);
        await Navigation.PopAsync();
    }

    private static string ProductName(Product product) => string.IsNullOrWhiteSpace(product.Model)
        ? product.Name
        : $"{product.Name} · {product.Model}";

    private static Grid FieldHeader(string text, Button action)
    {
        var label = Design.Field(text);
        label.VerticalOptions = LayoutOptions.Center;

        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1, GridUnitType.Star)));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.Add(label, 0);
        row.Add(action, 1);
        return row;
    }

    internal sealed record ProductOption(Product Product, string DisplayName);
}
