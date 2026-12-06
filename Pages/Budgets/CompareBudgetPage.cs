using BuildBudget.Data;
using BuildBudget.Pages.Prebuilts;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Budgets;

internal sealed class CompareBudgetPage : Screen
{
    private readonly BudgetDatabase _database;
    private readonly string _budgetName;
    private readonly decimal _quotedTotal;
    private readonly Picker _prebuilt = Design.Picker("Elige una PC prearmada");
    private readonly Border _selection;
    private readonly VerticalStackLayout _result = Design.Stack();
    private List<Prebuilt> _prebuilts = [];

    public CompareBudgetPage(BudgetDatabase database, string budgetName, decimal quotedTotal) : base("Comparar costos")
    {
        _database = database;
        _budgetName = budgetName;
        _quotedTotal = quotedTotal;
        _prebuilt.SelectedIndexChanged += (_, _) => RenderResult();

        _selection = Design.Card(Design.Field("PC prearmada", _prebuilt));
        _selection.IsVisible = false;
        Content = Design.Body(_selection, _result);
    }

    protected override async Task LoadAsync()
    {
        var selectedId = SelectedPrebuilt()?.Id;
        var prebuilts = await _database.GetPrebuiltsAsync();
        _prebuilt.SelectedIndex = -1;
        _prebuilts = prebuilts;
        _prebuilt.ItemsSource = _prebuilts.Select(prebuilt => $"{prebuilt.Name} · {Design.Cop(prebuilt.Price)}").ToList();
        _selection.IsVisible = _prebuilts.Count > 0;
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
            _result.Add(Design.Empty("Elige un equipo para comparar",
                "Registra una PC prearmada con su precio total.",
                Design.Primary("Registrar PC prearmada", () => Navigation.PushAsync(new NewPrebuiltPage(_database)))));
            return;
        }

        var prebuilt = SelectedPrebuilt();
        if (prebuilt is null)
            return;

        var difference = prebuilt.Price - _quotedTotal;
        var cheaper = difference switch
        {
            > 0 => "El armado por componentes cuesta menos",
            < 0 => "La PC prearmada cuesta menos",
            _ => "Las dos opciones cuestan lo mismo"
        };

        _result.Add(Design.Card(
            ComparePrice("Armado por componentes", _budgetName, _quotedTotal),
            Design.Divider(),
            ComparePrice("PC prearmada", prebuilt.Name, prebuilt.Price)));

        var outcome = difference == 0
            ? Design.Card(Design.Section(cheaper))
            : Design.Card(Design.Field(cheaper), Design.Heading(Design.Cop(Math.Abs(difference))), Design.Note("de diferencia"));
        outcome.BackgroundColor = Design.AccentSoft;
        outcome.Stroke = Design.AccentSoft;
        _result.Add(outcome);

        _result.Add(Design.Card(Design.Section("Especificaciones de la PC prearmada"), Design.Text(prebuilt.Specifications)));
    }

    private static Grid ComparePrice(string option, string name, decimal amount)
    {
        var price = Design.Section(Design.Cop(amount));
        price.HorizontalTextAlignment = TextAlignment.End;
        price.VerticalOptions = LayoutOptions.Center;

        var row = new Grid
        {
            ColumnSpacing = 12,
            ColumnDefinitions =
            {
                new ColumnDefinition(new GridLength(1.15, GridUnitType.Star)),
                new ColumnDefinition(GridLength.Star)
            }
        };
        row.Add(Design.Stack(Design.Field(option), Design.Note(name)));
        row.Add(price, 1);
        return row;
    }
}
