using System.Globalization;
using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Budgets;

internal sealed class PurchasePage : Screen
{
    private readonly BudgetDatabase _database;
    private readonly BudgetItem _item;
    private readonly Entry _actualPrice = Design.Entry("Ej. 349000", Keyboard.Numeric);

    public PurchasePage(BudgetDatabase database, BudgetItem item)
        : base(item.IsPurchased ? "Editar compra" : "Registrar compra")
    {
        _database = database;
        _item = item;
        _actualPrice.Text = item.ActualUnitPrice?.ToString(CultureInfo.InvariantCulture);

        var content = new List<View>
        {
            Design.Section(item.ProductName),
            Design.Note($"{item.Quantity} u. · {Design.Cop(item.QuotedPrice)} cotizados por unidad"),
            Design.Field("Precio real por unidad (COP)"),
            _actualPrice,
            Design.Primary("Guardar compra", SaveAsync)
        };
        if (item.IsPurchased)
            content.Add(Design.Secondary("Marcar como pendiente", MarkPendingAsync));

        Content = Design.Body(content.ToArray());
    }

    private async Task SaveAsync()
    {
        if (!Design.TryCop(_actualPrice.Text, out var amount))
        {
            await ShowErrorAsync("Escribe el precio real por unidad en pesos colombianos.");
            return;
        }

        await _database.SetPurchaseAsync(_item.Id, amount);
        await Navigation.PopAsync();
    }

    private async Task MarkPendingAsync()
    {
        await _database.SetPurchaseAsync(_item.Id, null);
        await Navigation.PopAsync();
    }
}
