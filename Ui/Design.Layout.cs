namespace BuildBudget.Ui;

internal static partial class Design
{
    private const double LayoutMaxWidth = 680;
    private const double PageMargin = 20;

    public static VerticalStackLayout Header(string title, string? supporting = null)
    {
        var header = Stack(Heading(title));
        header.Spacing = 4;
        if (!string.IsNullOrWhiteSpace(supporting))
            header.Add(Note(supporting));
        return header;
    }

    public static Border Empty(string title, string detail, Button? action = null)
    {
        var heading = Section(title);
        var message = Note(detail);
        return action is null ? Card(heading, message) : Card(heading, message, action);
    }

    public static Border Tag(string text, Color? foreground = null, Color? background = null) => new()
    {
        Content = Label(text, 13, foreground ?? Accent, bold: true),
        BackgroundColor = background ?? AccentSoft,
        StrokeThickness = 0,
        StrokeShape = Rounded(12),
        HorizontalOptions = LayoutOptions.Start,
        Padding = new Thickness(9, 4)
    };

    public static Border Row(string title, string? detail, Func<Task> action, string? trailing = null)
    {
        var name = Label(title, 16, Ink, bold: true);
        var text = Stack(name);
        text.Spacing = 3;
        if (!string.IsNullOrWhiteSpace(detail))
            text.Add(Note(detail));
        if (!string.IsNullOrWhiteSpace(trailing))
            text.Add(Label(trailing, 14, Accent, bold: true));

        var layout = new Grid
        {
            Padding = new Thickness(15, 12),
            ColumnSpacing = 10,
            ColumnDefinitions = { new(GridLength.Star), new(GridLength.Auto) }
        };
        layout.Add(text);
        var arrow = Label("›", 25, Accent);
        arrow.VerticalOptions = LayoutOptions.Center;
        layout.Add(arrow, 1);
        AutomationProperties.SetExcludedWithChildren(layout, true);

        var hitTarget = new Button
        {
            BackgroundColor = Colors.Transparent,
            CornerRadius = 16,
            MinimumHeightRequest = 52,
            Padding = 0
        };
        SemanticProperties.SetDescription(hitTarget, string.Join(". ",
            new[] { title, detail, trailing }.Where(value => !string.IsNullOrWhiteSpace(value))));
        AttachAction(hitTarget, action);

        var row = new Border
        {
            BackgroundColor = Surface,
            Stroke = Line,
            StrokeThickness = 1,
            StrokeShape = Rounded(16),
            Content = new Grid { Children = { layout, hitTarget } }
        };
        hitTarget.Pressed += (_, _) => row.BackgroundColor = AccentSoft;
        hitTarget.Released += (_, _) => row.BackgroundColor = Surface;
        return row;
    }

    public static BoxView Divider() => new() { Color = Line, HeightRequest = 1 };

    public static VerticalStackLayout Field(string label, View input, string? help = null)
    {
        var field = Stack(Field(label), Input(input, label));
        field.Spacing = 6;
        if (!string.IsNullOrWhiteSpace(help))
            field.Add(Note(help));
        return field;
    }

    public static Border Input(View input, string label)
    {
        var frame = new Border
        {
            Stroke = Line,
            StrokeThickness = 1,
            StrokeShape = Rounded(14),
            BackgroundColor = Surface,
            Padding = new Thickness(11, 0),
            Content = input
        };
        input.Focused += (_, _) => frame.Stroke = Accent;
        input.Unfocused += (_, _) => frame.Stroke = Line;
#if ANDROID
        input.HandlerChanged += (_, _) =>
        {
            if (input.Handler?.PlatformView is Android.Widget.EditText native)
                native.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
        };
#endif
        SemanticProperties.SetHint(input, label);
        return frame;
    }

    public static ScrollView Body(params View[] children)
    {
        var body = Stack(children);
        body.Spacing = 16;
        body.Padding = new Thickness(PageMargin, 16, PageMargin, 24);
        var scroll = new ScrollView { Content = body };
        LimitWidth(scroll, body);
        return scroll;
    }

    public static Grid Form(Button submit, params View[] children)
    {
        var content = Body(children);
        var footer = new Grid
        {
            BackgroundColor = Surface,
            RowDefinitions = { new(GridLength.Auto), new(GridLength.Auto) }
        };
        footer.Add(Divider());
        var actions = new ContentView
        {
            Padding = new Thickness(PageMargin, 10, PageMargin, 12),
            Content = submit
        };
        footer.Add(actions, 0, 1);
        LimitWidth(footer, actions);

        var layout = new Grid { RowDefinitions = { new(GridLength.Star), new(GridLength.Auto) } };
        layout.Add(content);
        layout.Add(footer, 0, 1);
        return layout;
    }

    private static void LimitWidth(VisualElement viewport, View content)
    {
        content.HorizontalOptions = LayoutOptions.Center;
        viewport.SizeChanged += (_, _) =>
        {
            if (viewport.Width > 0)
                content.WidthRequest = Math.Min(viewport.Width, LayoutMaxWidth);
        };
    }
}
