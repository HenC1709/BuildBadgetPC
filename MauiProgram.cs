using Microsoft.Extensions.DependencyInjection;
using BuildBudget.Data;

namespace BuildBudget;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder.UseMauiApp<App>();
        builder.ConfigureMauiHandlers(handlers => handlers.AddHandler<AppShell, BuildBudgetShellRenderer>());
        builder.Services.AddSingleton(_ => new BudgetDatabase(
            Path.Combine(FileSystem.AppDataDirectory, "buildbudget.db")));

        return builder.Build();
    }
}
