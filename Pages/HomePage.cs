using BuildBudget.Data;
using BuildBudget.Pages.Budgets;
using BuildBudget.Pages.Catalog;
using BuildBudget.Ui;

namespace BuildBudget.Pages;

public sealed class HomePage : Screen
{
    private readonly BudgetDatabase database;
    private readonly VerticalStackLayout overview = Design.Stack();

    public HomePage(BudgetDatabase database) : base("Inicio")
    {
        this.database = database;

        var heading = Design.Heading("BuildBudget");
        heading.FontSize = 28;
        heading.VerticalOptions = LayoutOptions.Center;
        var brand = new HorizontalStackLayout
        {
            Spacing = 10,
            Children = { CreateBrandIcon(), heading }
        };

        Content = Design.Body(
            brand,
            Design.Primary("Nueva cotización", () => Navigation.PushAsync(new QuoteFormPage(database))),
            overview,
            Design.Section("Registros"),
            Design.Secondary("Registrar producto", () => Navigation.PushAsync(new ProductFormPage(database))),
            Design.Secondary("Administrar tiendas", () => Navigation.PushAsync(new StoresPage(database))));
    }

    protected override async Task LoadAsync()
    {
        var budgets = await database.GetBudgetsAsync();
        var budget = budgets.FirstOrDefault();

        Border card;
        if (budget is null)
        {
            card = Design.Card(
                Design.Section("Arma tu presupuesto"),
                Design.Text("Define cuánto puedes gastar y agrega las cotizaciones de tus componentes."),
                Design.Primary("Crear presupuesto", () => Navigation.PushAsync(new NewBudgetPage(database))));
        }
        else
        {
            var items = await database.GetBudgetItemsAsync(budget.Id);
            var spent = items.Sum(item => (decimal)(item.ActualTotal ?? 0));
            var left = budget.Limit - spent;
            card = Design.Card(
                HeroLabel("Presupuesto más reciente", 14, Color.FromArgb("#C1D4C7")),
                HeroLabel(budget.Name, 22, Colors.White, bold: true),
                HeroLabel(Design.Cop(left), 32, Design.Lime, bold: true),
                HeroLabel(left < 0 ? "Restante · superaste el presupuesto" : "Restante", 14, Colors.White),
                HeroLabel($"Disponible {Design.Cop(budget.Limit)}", 14, Color.FromArgb("#C1D4C7")),
                HeroLabel($"Gastado {Design.Cop(spent)}", 14, Color.FromArgb("#C1D4C7")),
                Design.Action("Ver presupuesto", () => Navigation.PushAsync(new BudgetDetailPage(database, budget)),
                    Design.Lime, Design.Forest));
            card.BackgroundColor = Design.Forest;
            card.Stroke = Design.Forest;
            card.Padding = 20;
        }

        overview.Clear();
        overview.Add(card);
    }

    private static Border CreateBrandIcon() => new()
    {
        BackgroundColor = Design.Forest,
        StrokeThickness = 0,
        StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(12) },
        WidthRequest = 44,
        HeightRequest = 44,
        Content = new Image { Source = "buildbudgetmark.png", Aspect = Aspect.AspectFit }
    };

    private static Label HeroLabel(string value, int size, Color color, bool bold = false) => new()
    {
        Text = value,
        FontSize = size,
        TextColor = color,
        FontAttributes = bold ? FontAttributes.Bold : FontAttributes.None,
        LineBreakMode = LineBreakMode.WordWrap
    };
}
