using BuildBudget.Ui;

namespace BuildBudget.Pages.Catalog;

internal static class CatalogForm
{
    public static Label Error()
    {
        var label = Design.Note("");
        label.TextColor = Design.Danger;
        label.IsVisible = false;
        return label;
    }

    public static void Show(Label label, string? message)
    {
        label.Text = message;
        label.IsVisible = message is not null;
    }

    public static void AnnounceFirstError(params Label[] labels)
    {
        var error = Array.Find(labels, label => label.IsVisible);
        if (error?.Text is { Length: > 0 } message)
            SemanticScreenReader.Default.Announce(message);
    }
}
