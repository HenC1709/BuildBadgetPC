using System.Globalization;
using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Budgets;

internal sealed class PurchasePage : Screen
{
    private readonly BudgetDatabase _database;
    private readonly BudgetItem _item;
    private readonly Entry _actualPrice = Design.Entry("Ej. 349000", Keyboard.Numeric);
    private readonly Label _actualTotal = Design.Section("");

    public PurchasePage(BudgetDatabase database, BudgetItem item)
        : base(item.IsPurchased ? "Editar compra" : "Registrar compra")
    {
        _database = database;
        _item = item;
        _actualPrice.Text = item.ActualUnitPrice?.ToString(CultureInfo.InvariantCulture);
        _actualPrice.TextChanged += (_, _) => UpdateTotal();
        UpdateTotal();

        var status = item.IsPurchased
            ? Design.Tag("Comprado", Design.Success, Design.AccentSoft)
            : Design.Tag("Pendiente", Design.Muted, Design.Background);
        status.HorizontalOptions = LayoutOptions.Start;
        var content = new List<View>
        {
            Design.Card(
                status,
                Design.Section(item.ProductName),
                Design.Note($"{item.StoreName} · {item.Quantity} u."),
                Design.Text($"Cotización por unidad · {Design.Cop(item.QuotedPrice)}")),
            Design.Card(Design.Field("Precio real por unidad (COP)", _actualPrice), _actualTotal)
        };

        if (item.IsPurchased)
            content.Add(Design.Quiet("Volver a pendiente", MarkPendingAsync));

        var remove = Design.Quiet("Quitar del presupuesto", RemoveAsync);
        remove.TextColor = Design.Danger;
        content.Add(remove);

        Content = Design.Form(Design.Primary("Guardar compra", SaveAsync), content.ToArray());
    }

    private void UpdateTotal()
    {
        _actualTotal.IsVisible = Design.TryCop(_actualPrice.Text, out var price);
        if (_actualTotal.IsVisible)
            _actualTotal.Text = $"Total pagado · {Design.Cop((decimal)price * _item.Quantity)}";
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

    private async Task RemoveAsync()
    {
        var confirmed = await DisplayAlertAsync("Quitar componente",
            $"¿Quieres quitar {_item.ProductName} de este presupuesto?", "Quitar", "Cancelar");
        if (!confirmed)
            return;

        await _database.RemoveBudgetItemAsync(_item.Id);
        await Navigation.PopAsync();
    }
}
