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
        Content = Design.Body(_stores);
    }

    protected override async Task LoadAsync()
    {
        var stores = await _db.GetStoresAsync();
        _stores.Clear();

        if (stores.Count == 0)
        {
            _stores.Add(Design.Empty("Aún no hay tiendas", "Agrega una tienda para asociarla a tus cotizaciones.",
                Design.Primary("Nueva tienda", OpenStoreFormAsync)));
            return;
        }

        _stores.Add(Design.Primary("Nueva tienda", OpenStoreFormAsync));
        var rows = Design.Stack();
        rows.Spacing = 0;
        var contactList = Design.Card(rows);
        contactList.Padding = new Thickness(14, 0);
        _stores.Add(contactList);

        foreach (var store in stores)
        {
            if (rows.Count > 0)
                rows.Add(Design.Divider());
            var name = Design.Text(store.Name);
            name.FontAttributes = FontAttributes.Bold;
            var row = Design.Stack(name);
            row.Spacing = 4;
            row.Padding = new Thickness(0, 12);
            if (!string.IsNullOrWhiteSpace(store.Contact))
                row.Add(Design.Note(store.Contact));
            rows.Add(row);
        }
    }

    private Task OpenStoreFormAsync() => Navigation.PushAsync(new StoreFormPage(_db));
}
