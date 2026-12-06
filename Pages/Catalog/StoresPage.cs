using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Catalog;

public sealed class StoresPage : Screen
{
    private readonly BudgetDatabase _db;
    private readonly VerticalStackLayout _stores = Design.Stack();

    public StoresPage(BudgetDatabase db) : base("Tiendas")
    {
        _db = db;
        Content = Design.Body(
            Design.Heading("Tiendas"),
            Design.Primary("Nueva tienda", () => Navigation.PushAsync(new StoreFormPage(_db))),
            _stores);
    }

    protected override async Task LoadAsync()
    {
        var stores = await _db.GetStoresAsync();
        _stores.Clear();

        if (stores.Count == 0)
        {
            _stores.Add(Design.Card(Design.Text("Agrega las tiendas donde consultas precios.")));
            return;
        }

        foreach (var store in stores)
        {
            var name = Design.Section(store.Name);
            _stores.Add(string.IsNullOrWhiteSpace(store.Contact)
                ? Design.Card(name)
                : Design.Card(name, Design.Text(store.Contact)));
        }
    }
}
