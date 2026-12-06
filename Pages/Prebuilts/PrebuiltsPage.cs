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
            Design.Header("PC prearmadas"),
            Design.Primary("Registrar PC prearmada", () => Navigation.PushAsync(new NewPrebuiltPage(database))),
            _prebuilts);
    }

    protected override async Task LoadAsync()
    {
        var prebuilts = await _database.GetPrebuiltsAsync();
        _prebuilts.Children.Clear();

        if (prebuilts.Count == 0)
        {
            _prebuilts.Add(Design.Empty("Aún no tienes equipos registrados",
                "Guarda el precio y las especificaciones de un equipo para compararlo con un presupuesto."));
            return;
        }

        foreach (var prebuilt in prebuilts)
        {
            _prebuilts.Add(Design.Row(prebuilt.Name, null,
                () => Navigation.PushAsync(new PrebuiltDetailPage(prebuilt)), Design.Cop(prebuilt.Price)));
        }
    }
}

internal sealed class PrebuiltDetailPage : Screen
{
    public PrebuiltDetailPage(Prebuilt prebuilt) : base(prebuilt.Name)
    {
        var amount = Design.Card(Design.Field("Precio total"), Design.Heading(Design.Cop(prebuilt.Price)));
        amount.BackgroundColor = Design.AccentSoft;
        amount.Stroke = Design.AccentSoft;

        Content = Design.Body(
            amount,
            Design.Section("Especificaciones"),
            Design.Card(Design.Text(prebuilt.Specifications)));
    }
}
