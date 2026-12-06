using System.Globalization;
using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Catalog;

internal sealed class QuoteHistoryPage : Screen
{
    private static readonly CultureInfo Spanish = CultureInfo.GetCultureInfo("es-CO");
    private readonly BudgetDatabase _db;
    private readonly Product _product;
    private readonly VerticalStackLayout _history = Design.Stack();

    public QuoteHistoryPage(BudgetDatabase db, Product product) : base("Historial de precios")
    {
        _db = db;
        _product = product;
        _history.Spacing = 16;
        Content = Design.Body(Design.Header(product.Name), _history);
    }

    protected override async Task LoadAsync()
    {
        var quotes = await _db.GetQuotesAsync(_product.Id);
        _history.Clear();
        foreach (var day in quotes.GroupBy(quote => quote.QuotedAt.LocalDateTime.Date))
        {
            _history.Add(Design.Stack(
                Design.Section(day.Key.ToString("d MMMM yyyy", Spanish)),
                QuoteList.Build(day.ToArray(), timeOnly: true)));
        }
    }
}
