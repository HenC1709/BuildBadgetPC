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

        var form = Design.Stack();
        if (existing is null)
        {
            form.Add(Design.Field("Nombre"));
            form.Add(_name);
        }
        else
        {
            form.Add(Design.Text(existing.Name));
            _limit.Text = existing.Limit.ToString(CultureInfo.InvariantCulture);
        }

        form.Add(Design.Field("Presupuesto disponible (COP)"));
        form.Add(_limit);
        Content = Design.Body(form, Design.Primary("Guardar presupuesto", SaveAsync));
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
