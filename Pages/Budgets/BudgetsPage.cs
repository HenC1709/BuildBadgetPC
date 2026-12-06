using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Budgets;

public sealed class BudgetsPage : Screen
{
    private readonly BudgetDatabase _database;
    private readonly VerticalStackLayout _budgets = Design.Stack();

    public BudgetsPage(BudgetDatabase database) : base("Presupuestos")
    {
        _database = database;

        Content = Design.Body(
            Design.Header("Presupuestos"),
            Design.Primary("Nuevo presupuesto", () => Navigation.PushAsync(new NewBudgetPage(database))),
            _budgets);
    }

    protected override async Task LoadAsync()
    {
        var budgets = await _database.GetBudgetsAsync();
        _budgets.Children.Clear();

        if (budgets.Count == 0)
        {
            _budgets.Add(Design.Empty("Tu primer presupuesto",
                "Define un límite de gasto y elige las cotizaciones de tus componentes."));
            return;
        }

        foreach (var budget in budgets)
        {
            _budgets.Add(Design.Row(budget.Name, "Límite de gasto",
                () => Navigation.PushAsync(new BudgetDetailPage(_database, budget)), Design.Cop(budget.Limit)));
        }
    }
}
