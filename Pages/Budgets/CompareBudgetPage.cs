using BuildBudget.Data;
using BuildBudget.Pages.Prebuilts;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Budgets;

internal sealed class CompareBudgetPage : Screen
{
    private readonly BudgetDatabase _database;
    private readonly decimal _quotedTotal;
    private readonly Picker _prebuilt = Design.Picker("Elige una PC prearmada");
    private readonly VerticalStackLayout _result = Design.Stack();
    private List<Prebuilt> _prebuilts = [];

    public CompareBudgetPage(BudgetDatabase database, string budgetName, decimal quotedTotal) : base("Comparar costos")
    {
        _database = database;
        _quotedTotal = quotedTotal;
        _prebuilt.SelectedIndexChanged += (_, _) => RenderResult();

        Content = Design.Body(
            Design.Card(Design.Field("Total cotizado por componentes"), Design.Section(Design.Cop(quotedTotal)),
                Design.Note(budgetName)),
            Design.Field("PC prearmada"), _prebuilt, _result);
    }

    protected override async Task LoadAsync()
    {
        var selectedId = SelectedPrebuilt()?.Id;
        var prebuilts = await _database.GetPrebuiltsAsync();
        _prebuilt.SelectedIndex = -1;
        _prebuilts = prebuilts;
        _prebuilt.ItemsSource = _prebuilts.Select(prebuilt => $"{prebuilt.Name} · {Design.Cop(prebuilt.Price)}").ToList();
        _prebuilt.IsEnabled = _prebuilts.Count > 0;
        if (_prebuilts.Count > 0)
        {
            var match = _prebuilts.FindIndex(prebuilt => prebuilt.Id == selectedId);
            _prebuilt.SelectedIndex = Math.Max(0, match);
        }

        RenderResult();
    }

    private Prebuilt? SelectedPrebuilt() => _prebuilt.SelectedIndex >= 0 && _prebuilt.SelectedIndex < _prebuilts.Count
        ? _prebuilts[_prebuilt.SelectedIndex] : null;

    private void RenderResult()
    {
        _result.Children.Clear();

        if (_prebuilts.Count == 0)
        {
            _result.Add(Design.Card(
                Design.Text("Registra una PC prearmada para comparar los costos."),
                Design.Primary("Registrar PC prearmada", () => Navigation.PushAsync(new NewPrebuiltPage(_database)))));
            return;
        }

        var prebuilt = SelectedPrebuilt();
        if (prebuilt is null)
            return;

        var difference = prebuilt.Price - _quotedTotal;
        var conclusion = difference switch
        {
            > 0 => $"El armado por componentes cuesta {Design.Cop(difference)} menos.",
            < 0 => $"La PC prearmada cuesta {Design.Cop(-difference)} menos.",
            _ => "Las dos opciones cuestan lo mismo."
        };

        _result.Add(Design.Card(
            Design.Section(Design.Cop(prebuilt.Price)),
            Design.Text(prebuilt.Name),
            Design.Note(prebuilt.Specifications)));
        _result.Add(Design.Card(Design.Section("Diferencia"), Design.Text(conclusion)));
    }
}
