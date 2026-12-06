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
            Design.Heading("Presupuestos"),
            Design.Primary("Nuevo presupuesto", () => Navigation.PushAsync(new NewBudgetPage(database))),
            _budgets);
    }

    protected override async Task LoadAsync()
    {
        var budgets = await _database.GetBudgetsAsync();
        _budgets.Children.Clear();

        if (budgets.Count == 0)
        {
            _budgets.Add(Design.Card(Design.Text("Aún no tienes presupuestos"),
                Design.Note("Crea uno para elegir componentes y llevar el control de tus compras.")));
            return;
        }

        foreach (var budget in budgets)
        {
            _budgets.Add(Design.Card(
                Design.Section(budget.Name),
                Design.Text(Design.Cop(budget.Limit)),
                Design.Secondary("Ver presupuesto", () => Navigation.PushAsync(new BudgetDetailPage(_database, budget)))));
        }
    }
}
