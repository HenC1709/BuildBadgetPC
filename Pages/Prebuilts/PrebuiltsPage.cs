using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Prebuilts;

public sealed class PrebuiltsPage : Screen
{
    private readonly BudgetDatabase _database;
    private readonly VerticalStackLayout _prebuilts = Design.Stack();

    public PrebuiltsPage(BudgetDatabase database) : base("PC prearmadas")
    {
        _database = database;
        Content = Design.Body(
            Design.Heading("PC prearmadas"),
            Design.Primary("Registrar PC prearmada", () => Navigation.PushAsync(new NewPrebuiltPage(database))),
            _prebuilts);
    }

    protected override async Task LoadAsync()
    {
        var prebuilts = await _database.GetPrebuiltsAsync();
        _prebuilts.Children.Clear();

        if (prebuilts.Count == 0)
        {
            _prebuilts.Add(Design.Card(Design.Text("Aún no tienes PC prearmadas"),
                Design.Note("Guarda el precio total y las especificaciones de un equipo para compararlo con tus presupuestos.")));
            return;
        }

        foreach (var prebuilt in prebuilts)
        {
            _prebuilts.Add(Design.Card(
                Design.Section(prebuilt.Name),
                Design.Text(Design.Cop(prebuilt.Price)),
                Design.Note(prebuilt.Specifications)));
        }
    }
}
