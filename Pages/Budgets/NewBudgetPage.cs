using System.Globalization;
using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Budgets;

public sealed class NewBudgetPage : Screen
{
    private readonly BudgetDatabase _database;
    private readonly Budget? _existing;
    private readonly Entry _name = Design.Entry("Ej. PC para edición");
    private readonly Entry _limit = Design.Entry("Ej. 4500000", Keyboard.Numeric);

    public NewBudgetPage(BudgetDatabase database) : this(database, null)
    {
    }

    internal NewBudgetPage(BudgetDatabase database, Budget? existing)
        : base(existing is null ? "Nuevo presupuesto" : "Editar límite")
    {
        _database = database;
        _existing = existing;

        View identity = existing is null ? Design.Field("Nombre del presupuesto", _name) : Design.Section(existing.Name);
        if (existing is not null)
            _limit.Text = existing.Limit.ToString(CultureInfo.InvariantCulture);

        var submit = Design.Primary(existing is null ? "Crear presupuesto" : "Guardar límite", SaveAsync);
        Content = Design.Form(submit,
            Design.Card(identity, Design.Field("Límite de gasto (COP)", _limit)));
    }

    private async Task SaveAsync()
    {
        var name = _name.Text?.Trim();
        if (_existing is null && string.IsNullOrEmpty(name))
        {
            await ShowErrorAsync("Escribe un nombre para el presupuesto.");
            return;
        }

        if (!Design.TryCop(_limit.Text, out var limit))
        {
            await ShowErrorAsync("Escribe un presupuesto válido en pesos colombianos.");
            return;
        }

        if (_existing is null)
            await _database.AddBudgetAsync(name!, limit);
        else
            await _database.UpdateBudgetLimitAsync(_existing.Id, limit);

        await Navigation.PopAsync();
    }
}
