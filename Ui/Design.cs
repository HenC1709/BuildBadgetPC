using System.Globalization;
using System.Text.RegularExpressions;
using BuildBudget.Data;
using Microsoft.Maui.Controls.Shapes;

namespace BuildBudget.Ui;

internal static partial class Design
{
    public static readonly Color Ink = Color.FromArgb("#142D25");
    public static readonly Color Muted = Color.FromArgb("#52665D");
    public static readonly Color Accent = Color.FromArgb("#155D47");
    public static readonly Color AccentSoft = Color.FromArgb("#E4EFE8");
    public static readonly Color Surface = Colors.White;
    public static readonly Color Background = Color.FromArgb("#F4F6F3");
    public static readonly Color Line = Color.FromArgb("#DCE5DE");
    public static readonly Color Success = Color.FromArgb("#146047");
    public static readonly Color Danger = Color.FromArgb("#A92F2B");
    public static readonly Color Forest = Color.FromArgb("#132F26");
    public static readonly Color Lime = Color.FromArgb("#DAF478");
    private static readonly CultureInfo Colombian = CultureInfo.GetCultureInfo("es-CO");

    public static Label Heading(string text) => Label(text, 32, Ink, bold: true, heading: true);
    public static Label Section(string text) => Label(text, 19, Ink, bold: true, heading: true);
    public static Label Text(string text) => Label(text, 16, Ink);
    public static Label Note(string text) => Label(text, 14, Muted);
    public static Label Field(string text) => Label(text, 14, Ink, bold: true);

    private static Label Label(string text, double size, Color color, bool bold = false, bool heading = false)
    {
        var label = new Label
        {
            Text = text,
            FontSize = size,
            TextColor = color,
            FontAttributes = bold ? FontAttributes.Bold : FontAttributes.None,
            LineBreakMode = LineBreakMode.WordWrap
        };

        if (heading)
            SemanticProperties.SetHeadingLevel(label, size >= 30 ? SemanticHeadingLevel.Level1 : SemanticHeadingLevel.Level2);
        return label;
    }

    public static Button Primary(string text, Func<Task> action) =>
        Action(text, action, Accent, Colors.White);

    public static Button Secondary(string text, Func<Task> action) =>
        Action(text, action, AccentSoft, Accent);

    public static Button Action(string text, Func<Task> action, Color background, Color foreground)
    {
        var button = new Button
        {
            Text = text,
            TextColor = foreground,
            BackgroundColor = background,
            FontSize = 15,
            FontAttributes = FontAttributes.Bold,
            MinimumHeightRequest = 48,
            CornerRadius = 13,
            Padding = new Thickness(12, 11),
            LineBreakMode = LineBreakMode.WordWrap
        };

        var isRunning = false;
        button.Clicked += async (_, _) =>
        {
            if (isRunning)
                return;

            isRunning = true;
            try
            {
                await action();
            }
            catch (Exception error)
            {
                if (Shell.Current?.CurrentPage is Screen screen)
                    await screen.ReportAsync(error);
                else
                    System.Diagnostics.Debug.WriteLine(error);
            }
            finally
            {
                isRunning = false;
            }
        };
        return button;
    }

    public static Border Card(params View[] children) => new()
    {
        Stroke = Line,
        StrokeThickness = 1,
        StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(18) },
        BackgroundColor = Surface,
        Padding = 16,
        Content = Stack(children)
    };

    public static VerticalStackLayout Stack(params View[] children)
    {
        var stack = new VerticalStackLayout { Spacing = 8 };
        foreach (var child in children)
            stack.Add(child);
        return stack;
    }

    public static ScrollView Body(params View[] children)
    {
        var body = Stack(children);
        body.Spacing = 16;
        body.Padding = new Thickness(20, 14, 20, 26);
        body.HorizontalOptions = LayoutOptions.Center;
        var scroll = new ScrollView { Content = body };
        scroll.SizeChanged += (_, _) =>
        {
            if (scroll.Width > 0)
                body.WidthRequest = Math.Min(scroll.Width, 680);
        };
        return scroll;
    }

    public static Entry Entry(string placeholder, Keyboard? keyboard = null)
    {
        var entry = new Entry
        {
            Placeholder = placeholder,
            Keyboard = keyboard ?? Keyboard.Default,
            FontSize = 16,
            TextColor = Ink,
            PlaceholderColor = Muted,
            MinimumHeightRequest = 48
        };
        return entry;
    }

    public static Editor Editor(string placeholder) => new()
    {
        Placeholder = placeholder,
        FontSize = 16,
        TextColor = Ink,
        PlaceholderColor = Muted,
        AutoSize = EditorAutoSizeOption.TextChanges,
        MinimumHeightRequest = 88
    };

    public static Picker Picker(string title) => new()
    {
        Title = title,
        FontSize = 16,
        TextColor = Ink,
        TitleColor = Muted,
        MinimumHeightRequest = 48
    };

    public static string Cop(decimal pesos) => pesos.ToString("N0", Colombian) + " COP";

    public static bool TryCop(string? text, out long pesos)
    {
        pesos = 0;
        var input = (text ?? "").Trim();
        if (input.StartsWith('$'))
            input = input[1..].TrimStart();
        if (input.EndsWith("COP", StringComparison.OrdinalIgnoreCase))
            input = input[..^3].TrimEnd();

        if (!WholePesos().IsMatch(input))
            return false;

        var digits = input.Replace(".", "").Replace(" ", "").Replace("\u00A0", "").Replace("\u202F", "");
        return long.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out pesos) &&
            pesos <= BudgetDatabase.MaxPrice;
    }

    [GeneratedRegex(@"\A(?:[0-9]+|[0-9]{1,3}(?:[. \u00A0\u202F][0-9]{3})+)\z")]
    private static partial Regex WholePesos();
}
