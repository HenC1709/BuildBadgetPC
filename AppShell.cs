using BuildBudget.Data;
using BuildBudget.Pages;
using BuildBudget.Pages.Budgets;
using BuildBudget.Pages.Catalog;
using BuildBudget.Pages.Prebuilts;
using BuildBudget.Ui;

namespace BuildBudget;

public sealed class AppShell : Shell
{
    public AppShell(BudgetDatabase database)
    {
        FlyoutBehavior = FlyoutBehavior.Disabled;
        SetBackgroundColor(this, Design.Background);
        SetForegroundColor(this, Design.Ink);
        SetTitleColor(this, Design.Ink);
        SetTabBarBackgroundColor(this, Design.Surface);
        SetTabBarForegroundColor(this, Design.Accent);
        SetTabBarTitleColor(this, Design.Accent);
        SetTabBarUnselectedColor(this, Design.Muted);

        var tabs = new TabBar();
        tabs.Items.Add(CreateTab("Inicio", "inicio", "nav_home.png", () => new HomePage(database)));
        tabs.Items.Add(CreateTab("Productos", "productos", "nav_products.png", () => new CatalogPage(database)));
        tabs.Items.Add(CreateTab("Presupuestos", "presupuestos", "nav_budgets.png", () => new BudgetsPage(database)));
        tabs.Items.Add(CreateTab("Prearmadas", "prearmadas", "nav_prebuilts.png", () => new PrebuiltsPage(database)));
        Items.Add(tabs);
    }

    private static Tab CreateTab(string title, string route, string icon, Func<Screen> page)
    {
        var tab = new Tab { Title = title, Route = route, Icon = icon };
        tab.Items.Add(new ShellContent
        {
            Route = route + "-raiz",
            ContentTemplate = new DataTemplate(() =>
            {
                var screen = page();
                SetNavBarIsVisible(screen, false);
                return screen;
            })
        });
        return tab;
    }
}
