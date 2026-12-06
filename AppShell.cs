using BuildBudget.Data;
using BuildBudget.Pages;
using BuildBudget.Pages.Budgets;
using BuildBudget.Pages.Catalog;
using BuildBudget.Pages.Prebuilts;
using BuildBudget.Ui;
using Google.Android.Material.BottomNavigation;
using Google.Android.Material.Navigation;
using Microsoft.Maui.Controls.Handlers.Compatibility;
using Microsoft.Maui.Controls.Platform.Compatibility;

namespace BuildBudget;

public sealed class AppShell : Shell
{
    private readonly Tab homeTab;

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
        homeTab = CreateTab("Inicio", "inicio", "nav_home.png", () => new HomePage(database));
        tabs.Items.Add(homeTab);
        tabs.Items.Add(CreateTab("Productos", "productos", "nav_products.png", () => new CatalogPage(database)));
        tabs.Items.Add(CreateTab("Presupuestos", "presupuestos", "nav_budgets.png", () => new BudgetsPage(database)));
        tabs.Items.Add(CreateTab("Prearmadas", "prearmadas", "nav_prebuilts.png", () => new PrebuiltsPage(database)));
        Items.Add(tabs);
    }

    protected override bool OnBackButtonPressed()
    {
        if (CurrentPage is Screen { IsActionRunning: true })
            return true;

        if (CurrentItem is not TabBar tabs || tabs.CurrentItem is not { Stack.Count: <= 1 } section)
            return base.OnBackButtonPressed();

        if (section != homeTab)
            tabs.CurrentItem = homeTab;

        return true;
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
                SetTabBarIsVisible(screen, true);
                return screen;
            })
        });
        return tab;
    }
}

internal sealed class BuildBudgetShellRenderer : ShellRenderer
{
    protected override IShellBottomNavViewAppearanceTracker CreateBottomNavViewAppearanceTracker(ShellItem shellItem) =>
        new NavigationAppearance(this, shellItem);

    private sealed class NavigationAppearance(IShellContext context, ShellItem item)
        : ShellBottomNavViewAppearanceTracker(context, item)
    {
        public override void SetAppearance(BottomNavigationView view, IShellAppearanceElement appearance)
        {
            base.SetAppearance(view, appearance);
            KeepLabelsVisible(view);
        }

        public override void ResetAppearance(BottomNavigationView view)
        {
            base.ResetAppearance(view);
            KeepLabelsVisible(view);
        }

        private static void KeepLabelsVisible(BottomNavigationView view)
        {
            view.LabelVisibilityMode = NavigationBarView.LabelVisibilityLabeled;
            view.ItemHorizontalTranslationEnabled = false;
        }
    }
}
