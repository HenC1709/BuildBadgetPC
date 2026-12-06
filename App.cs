using BuildBudget.Data;

namespace BuildBudget;

public sealed class App(BudgetDatabase database) : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        UserAppTheme = AppTheme.Light;
        return new Window(new AppShell(database));
    }
}
