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
        heading.VerticalOptions = LayoutOptions.Center;
        var brand = new HorizontalStackLayout
        {
            Spacing = 12,
            Children = { CreateBrandIcon(), heading }
        };

        Content = Design.Form(
            Design.Primary("Nueva cotización", () => Navigation.PushAsync(new QuoteFormPage(database))),
            brand,
            overview,
            Design.Stack(
                Design.Section("Catálogo"),
                Design.Row("Nuevo producto", "Nombre, modelo y especificaciones",
                    () => Navigation.PushAsync(new ProductFormPage(database))),
                Design.Row("Tiendas", "Consulta o registra tus tiendas",
                    () => Navigation.PushAsync(new StoresPage(database)))));
    }

    protected override async Task LoadAsync()
    {
        var budgets = await database.GetBudgetsAsync();
        var budget = budgets.FirstOrDefault();

        Border card;
        if (budget is null)
        {
            card = Design.Empty("Tu primer presupuesto",
                "Agrega tus componentes y calcula cuánto te queda por gastar.",
                Design.Secondary("Crear presupuesto", () => Navigation.PushAsync(new NewBudgetPage(database))));
        }
        else
        {
            var items = await database.GetBudgetItemsAsync(budget.Id);
            var spent = items.Sum(item => (decimal)(item.ActualTotal ?? 0));
            card = Design.Balance(budget.Limit, spent, budget.Name, "Presupuesto más reciente",
                () => Navigation.PushAsync(new BudgetDetailPage(database, budget)));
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
}
