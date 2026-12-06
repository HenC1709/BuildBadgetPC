using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Catalog;

public sealed class ProductFormPage : Screen
{
    private readonly BudgetDatabase _db;
    private readonly Action<Product>? _onSaved;
    private readonly Entry _name = Design.Entry("Ej. Kingston Fury Beast");
    private readonly Entry _category = Design.Entry("Ej. Memoria RAM");
    private readonly Entry _model = Design.Entry("Ej. KF432C16BB/16");
    private readonly Editor _specifications = Design.Editor("Ej. 16 GB DDR4, 3200 MHz");

    public ProductFormPage(BudgetDatabase db, Action<Product>? onSaved = null) : base("Nuevo producto")
    {
        _db = db;
        _onSaved = onSaved;

        Content = Design.Body(
            Design.Card(
                Design.Field("Nombre"), _name,
                Design.Field("Categoría"), _category,
                Design.Field("Modelo (opcional)"), _model,
                Design.Field("Especificaciones (opcional)"), _specifications),
            Design.Primary("Guardar producto", SaveAsync));
    }

    private async Task SaveAsync()
    {
        var name = _name.Text?.Trim() ?? "";
        var category = _category.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(category))
        {
            await ShowErrorAsync("Escribe el nombre y la categoría del producto.");
            return;
        }

        var saved = await _db.AddProductAsync(
            name, category, _model.Text?.Trim() ?? "", _specifications.Text?.Trim() ?? "");
        _onSaved?.Invoke(saved);
        await Navigation.PopAsync();
    }
}
