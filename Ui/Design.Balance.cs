namespace BuildBudget.Ui;

internal static partial class Design
{
    public static Border Balance(decimal limit, decimal spent, string? name = null, string? label = null,
        Func<Task>? open = null)
    {
        var remaining = limit - spent;
        var content = Stack();
        content.Spacing = 12;
        if (!string.IsNullOrWhiteSpace(label))
            content.Add(Label(label, 14, HeroMuted));
        if (!string.IsNullOrWhiteSpace(name))
            content.Add(Label(name, 20, Colors.White, bold: true));

        var amount = Label(Cop(Math.Abs(remaining)), 32, Lime, bold: true);
        var caption = Label(remaining >= 0 ? "Saldo restante" : "Exceso de gasto", 14, HeroMuted, bold: true);
        var balance = Stack(caption, amount);
        balance.Spacing = 2;
        content.Add(balance);
        content.Add(SpendTrack(limit, spent));

        var totals = new Grid
        {
            ColumnSpacing = 14,
            ColumnDefinitions = { new(GridLength.Star), new(GridLength.Star) }
        };
        totals.Add(BalanceMetric("Límite", limit));
        totals.Add(BalanceMetric("Gastado", spent), 1);
        content.Add(totals);

        if (open is not null)
            content.Add(Action("Ver presupuesto", open, Accent, Colors.White));

        return new Border
        {
            BackgroundColor = Forest,
            StrokeThickness = 0,
            StrokeShape = Rounded(24),
            Padding = 19,
            Content = content
        };
    }

    private static VerticalStackLayout BalanceMetric(string label, decimal amount)
    {
        var value = Label(Cop(amount), 15, Colors.White, bold: true);
        value.LineBreakMode = LineBreakMode.CharacterWrap;
        var block = Stack(Label(label, 13, HeroMuted), value);
        block.Spacing = 3;
        return block;
    }

    private static Border SpendTrack(decimal limit, decimal spent)
    {
        var fill = limit > 0 ? (double)Math.Clamp(spent / limit, 0, 1) : spent > 0 ? 1 : 0;
        var track = new Border
        {
            HeightRequest = 6,
            BackgroundColor = Accent,
            StrokeThickness = 0,
            StrokeShape = Rounded(3)
        };
        if (fill == 0)
            return track;

        var scale = new Grid
        {
            ColumnDefinitions = { new(new GridLength(fill, GridUnitType.Star)),
                new(new GridLength(1 - fill, GridUnitType.Star)) }
        };
        scale.Add(new Border { BackgroundColor = Lime, StrokeThickness = 0, StrokeShape = Rounded(3) });
        track.Content = scale;
        return track;
    }
}
