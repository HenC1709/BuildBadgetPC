using System.Globalization;
using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Catalog;

internal static class QuoteList
{
    private static readonly CultureInfo Spanish = CultureInfo.GetCultureInfo("es-CO");

    public static Border Build(IReadOnlyList<Quote> quotes, long? bestPrice = null, bool timeOnly = false)
    {
        var rows = Design.Stack();
        rows.Spacing = 0;
        for (var index = 0; index < quotes.Count; index++)
        {
            if (index > 0)
                rows.Add(Design.Divider());
            var quote = quotes[index];
            rows.Add(QuoteRow(quote, quote.Price == bestPrice, timeOnly));
        }

        var card = Design.Card(rows);
        card.Padding = new Thickness(14, 0);
        return card;
    }

    private static Grid QuoteRow(Quote quote, bool isBest, bool timeOnly)
    {
        var local = quote.QuotedAt.ToLocalTime();
        var date = local.ToString(timeOnly ? "HH:mm:ss" : "d MMM yyyy · HH:mm", Spanish);
        var store = Design.Text(quote.StoreName);
        store.FontAttributes = FontAttributes.Bold;
        var details = Design.Stack(store, Design.Note(date));
        details.Spacing = 3;
        details.VerticalOptions = LayoutOptions.Center;

        var amount = Design.Text(Design.Cop(quote.Price));
        amount.FontAttributes = FontAttributes.Bold;
        amount.HorizontalTextAlignment = TextAlignment.End;
        var price = Design.Stack(amount);
        price.Spacing = 5;
        price.VerticalOptions = LayoutOptions.Center;
        if (isBest)
        {
            amount.TextColor = Design.Success;
            var tag = Design.Tag("Mejor precio");
            tag.HorizontalOptions = LayoutOptions.End;
            price.Add(tag);
        }

        var row = new Grid { ColumnSpacing = 12, Padding = new Thickness(0, 13) };
        row.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(56, GridUnitType.Star)));
        row.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(44, GridUnitType.Star)));
        row.Add(details, 0);
        row.Add(price, 1);
        return row;
    }
}
