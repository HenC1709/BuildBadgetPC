namespace BuildBudget.Ui;

public abstract class Screen : ContentPage
{
    private bool isLoading;
    private bool reloadRequested;

    internal bool IsActionRunning { get; private set; }

    protected Screen(string title)
    {
        Title = title;
        BackgroundColor = Design.Background;
        SafeAreaEdges = SafeAreaEdges.All;
        Shell.SetTabBarIsVisible(this, false);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (isLoading)
        {
            reloadRequested = true;
            return;
        }

        isLoading = true;
        try
        {
            do
            {
                reloadRequested = false;
                await LoadAsync();
            }
            while (reloadRequested);
        }
        catch (Exception error)
        {
            await ReportAsync(error);
        }
        finally
        {
            isLoading = false;
        }
    }

    protected virtual Task LoadAsync() => Task.CompletedTask;

    internal async Task RunActionAsync(Func<Task> action)
    {
        if (IsActionRunning)
            return;

        IsActionRunning = true;
        try
        {
            await action();
        }
        catch (Exception error)
        {
            await ReportAsync(error);
        }
        finally
        {
            IsActionRunning = false;
        }
    }

    protected Task ShowErrorAsync(string message) =>
        DisplayAlertAsync("Revisa los datos", message, "Aceptar");

    private Task ReportAsync(Exception error)
    {
        System.Diagnostics.Debug.WriteLine(error);
        return error is ArgumentException or InvalidOperationException
            ? ShowErrorAsync(error.Message)
            : DisplayAlertAsync("No se completó la operación",
                "Vuelve a intentarlo. Si el problema continúa, cierra y abre BuildBudget.", "Aceptar");
    }
}
