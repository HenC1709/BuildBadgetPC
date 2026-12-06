using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Budgets;

public sealed class BudgetDetailPage : Screen
{
    private readonly BudgetDatabase _database;
    private readonly VerticalStackLayout _summary = Design.Stack();
    private readonly VerticalStackLayout _components = Design.Stack();
    private readonly Button _compare;
    private Budget _budget;
    private decimal _quotedTotal;

    public BudgetDetailPage(BudgetDatabase database, Budget budget) : base(budget.Name)
    {
        _database = database;
        _budget = budget;
        _compare = Design.Secondary("Comparar con PC prearmada", OpenComparisonAsync);
        _compare.IsVisible = false;

        Content = Design.Body(
            _summary,
            Design.Primary("Agregar componente", () => Navigation.PushAsync(new AddBudgetItemPage(_database, _budget.Id))),
            _compare,
            Design.Section("Componentes"),
            _components);
    }

    protected override async Task LoadAsync()
    {
        _budget = await _database.GetBudgetAsync(_budget.Id) ?? _budget;
        var items = await _database.GetBudgetItemsAsync(_budget.Id);
        _quotedTotal = items.Sum(item => (decimal)item.QuotedTotal);
        var spent = items.Sum(item => (decimal)(item.ActualTotal ?? 0));
        var remaining = _budget.Limit - spent;

        _summary.Children.Clear();
        _summary.Add(Design.Card(
            Metric("Presupuesto disponible", _budget.Limit),
            Metric("Gastado", spent),
            Metric("Restante", remaining, remaining < 0 ? Design.Danger : Design.Success),
            Metric("Total cotizado", _quotedTotal),
            Design.Secondary("Editar límite", () => Navigation.PushAsync(new NewBudgetPage(_database, _budget)))));

        _compare.IsVisible = items.Count > 0;
        _components.Children.Clear();
        if (items.Count == 0)
        {
            _components.Add(Design.Card(Design.Text("Este presupuesto está vacío"),
                Design.Note("Agrega un producto que tenga una cotización guardada.")));
        }

        foreach (var item in items)
            _components.Add(ComponentCard(item));
    }

    private static Grid Metric(string caption, decimal amount, Color? textColor = null)
    {
        var price = Design.Text(Design.Cop(amount));
        price.FontAttributes = FontAttributes.Bold;
        price.TextColor = textColor ?? Design.Ink;
        price.HorizontalTextAlignment = TextAlignment.End;

        var row = new Grid
        {
            ColumnSpacing = 12,
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Star },
                new ColumnDefinition { Width = GridLength.Auto }
            }
        };
        row.Add(Design.Text(caption));
        row.Add(price, 1);
        return row;
    }

    private Border ComponentCard(BudgetItem item)
    {
        var status = Design.Note(item.IsPurchased ? "Comprado" : "Pendiente");
        status.TextColor = item.IsPurchased ? Design.Success : Design.Muted;

        var actions = new Grid
        {
            ColumnSpacing = 8,
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Star },
                new ColumnDefinition { Width = GridLength.Auto }
            }
        };
        actions.Add(Design.Secondary(item.IsPurchased ? "Editar compra" : "Registrar compra",
            () => Navigation.PushAsync(new PurchasePage(_database, item))));
        actions.Add(Design.Secondary("Quitar", () => RemoveAsync(item)), 1);

        var content = new List<View>
        {
            Design.Section(item.ProductName),
            status,
            Design.Note($"{item.StoreName} · {Design.Cop(item.QuotedPrice)} por unidad"),
            Design.Text($"{item.Quantity} u. · {Design.Cop(item.QuotedTotal)} cotizados")
        };
        if (item.ActualTotal is long actualTotal)
            content.Add(Design.Text($"{Design.Cop(actualTotal)} pagados"));

        content.Add(actions);
        return Design.Card(content.ToArray());
    }

    private Task OpenComparisonAsync() => Navigation.PushAsync(new CompareBudgetPage(_database, _budget.Name, _quotedTotal));

    private async Task RemoveAsync(BudgetItem item)
    {
        var confirmed = await DisplayAlertAsync("Quitar componente",
            $"¿Quieres quitar {item.ProductName} de este presupuesto?", "Quitar", "Cancelar");
        if (!confirmed)
            return;

        await _database.RemoveBudgetItemAsync(item.Id);
        await LoadAsync();
    }
}
