using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Budgets;

public sealed class BudgetDetailPage : Screen
{
    private readonly BudgetDatabase _database;
    private readonly VerticalStackLayout _summary = Design.Stack();
    private readonly VerticalStackLayout _components = Design.Stack();
    private Budget _budget;

    public BudgetDetailPage(BudgetDatabase database, Budget budget) : base(budget.Name)
    {
        _database = database;
        _budget = budget;
        Content = Design.Body(
            _summary,
            Design.Primary("Agregar componente", () => Navigation.PushAsync(new AddBudgetItemPage(_database, _budget.Id))),
            _components);
    }

    protected override async Task LoadAsync()
    {
        _budget = await _database.GetBudgetAsync(_budget.Id) ?? _budget;
        var items = await _database.GetBudgetItemsAsync(_budget.Id);
        var spent = items.Sum(item => (decimal)(item.ActualTotal ?? 0));
        var quotedTotal = items.Sum(item => (decimal)item.QuotedTotal);

        _summary.Children.Clear();
        _summary.Add(Design.Balance(_budget.Limit, spent));

        var editLimit = Design.Quiet("Editar límite", () => Navigation.PushAsync(new NewBudgetPage(_database, _budget)));
        editLimit.HorizontalOptions = LayoutOptions.End;
        _summary.Add(editLimit);

        if (items.Count > 0)
        {
            _summary.Add(Design.Row("Comparar con PC prearmada", "Total cotizado por componentes",
                () => Navigation.PushAsync(new CompareBudgetPage(_database, _budget.Name, quotedTotal)),
                Design.Cop(quotedTotal)));
        }

        _components.Children.Clear();
        if (items.Count == 0)
        {
            _components.Add(Design.Empty("Todavía sin componentes",
                "Agrega un producto y elige la cotización que usarás para tu presupuesto."));
            return;
        }

        var purchased = items.Where(item => item.IsPurchased).ToList();
        _components.Add(Design.Section("Componentes"));
        _components.Add(Design.Note($"{purchased.Count} de {items.Count} comprados"));
        AddGroup("Pendientes", items.Where(item => !item.IsPurchased).ToList());
        AddGroup("Comprados", purchased);
    }

    private void AddGroup(string heading, IReadOnlyList<BudgetItem> items)
    {
        if (items.Count == 0)
            return;

        _components.Add(Design.Field(heading));
        foreach (var item in items)
        {
            _components.Add(Design.Row(item.ProductName, $"{item.StoreName} · {item.Quantity} u.",
                () => Navigation.PushAsync(new PurchasePage(_database, item)),
                Design.Cop(item.ActualTotal ?? item.QuotedTotal)));
        }
    }
}
