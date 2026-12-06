using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Catalog;

public sealed class QuoteFormPage : Screen
{
    private readonly BudgetDatabase _db;
    private readonly Picker _products = Design.Picker("Selecciona un producto");
    private readonly Picker _stores = Design.Picker("Selecciona una tienda");
    private readonly Entry _price = Design.Entry("Ej. 450000", Keyboard.Numeric);
    private int? _productToSelect;
    private int? _storeToSelect;

    public QuoteFormPage(BudgetDatabase db, Product? product = null) : base("Nueva cotización")
    {
        _db = db;
        _productToSelect = product?.Id;
        _products.ItemDisplayBinding = Binding.Create(static (ProductOption option) => option.DisplayName);
        _stores.ItemDisplayBinding = Binding.Create(static (Store store) => store.Name);

        var addProduct = Design.Secondary("Nuevo producto", () => Navigation.PushAsync(
            new ProductFormPage(_db, saved => _productToSelect = saved.Id)));
        var addStore = Design.Secondary("Nueva tienda", () => Navigation.PushAsync(
            new StoreFormPage(_db, saved => _storeToSelect = saved.Id)));

        Content = Design.Body(
            Design.Card(
                FieldHeader("Producto", addProduct), _products,
                FieldHeader("Tienda", addStore), _stores,
                Design.Field("Precio en COP"), _price),
            Design.Primary("Guardar cotización", SaveAsync));
    }

    protected override async Task LoadAsync()
    {
        var productId = _productToSelect ?? (_products.SelectedItem as ProductOption)?.Product.Id;
        var storeId = _storeToSelect ?? (_stores.SelectedItem as Store)?.Id;
        var products = await _db.GetProductsAsync();
        var stores = await _db.GetStoresAsync();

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
        if (_products.SelectedItem is not ProductOption product || _stores.SelectedItem is not Store store)
        {
            await ShowErrorAsync("Selecciona un producto y una tienda.");
            return;
        }

        if (!Design.TryCop(_price.Text, out var price) || price <= 0)
        {
            await ShowErrorAsync("Escribe un precio válido en pesos colombianos.");
            return;
        }

        await _db.AddQuoteAsync(product.Product.Id, store.Id, price);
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
