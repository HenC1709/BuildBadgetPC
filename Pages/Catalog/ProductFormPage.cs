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
    private readonly Label _nameError = CatalogForm.Error();
    private readonly Label _categoryError = CatalogForm.Error();

    public ProductFormPage(BudgetDatabase db, Action<Product>? onSaved = null) : base("Nuevo producto")
    {
        _db = db;
        _onSaved = onSaved;

        _name.ReturnType = ReturnType.Next;
        _category.ReturnType = ReturnType.Next;
        _model.ReturnType = ReturnType.Next;
        _name.Completed += (_, _) => _category.Focus();
        _category.Completed += (_, _) => _model.Focus();
        _model.Completed += (_, _) => _specifications.Focus();
        _name.TextChanged += (_, _) => _nameError.IsVisible = false;
        _category.TextChanged += (_, _) => _categoryError.IsVisible = false;

        Content = Design.Form(Design.Primary("Guardar producto", SaveAsync),
            Design.Card(
                Design.Field("Nombre del producto", _name), _nameError,
                Design.Field("Categoría", _category), _categoryError),
            Design.Card(
                Design.Field("Modelo (opcional)", _model),
                Design.Field("Especificaciones (opcional)", _specifications)));
    }

    private async Task SaveAsync()
    {
        var name = _name.Text?.Trim() ?? "";
        var category = _category.Text?.Trim() ?? "";
        CatalogForm.Show(_nameError, name.Length == 0 ? "Escribe un nombre." : null);
        CatalogForm.Show(_categoryError, category.Length == 0 ? "Escribe una categoría." : null);
        if (name.Length == 0 || category.Length == 0)
        {
            CatalogForm.AnnounceFirstError(_nameError, _categoryError);
            (name.Length == 0 ? _name : _category).Focus();
            return;
        }

        _name.Unfocus();
        _category.Unfocus();
        _model.Unfocus();
        _specifications.Unfocus();
        var saved = await _db.AddProductAsync(
            name, category, _model.Text?.Trim() ?? "", _specifications.Text?.Trim() ?? "");
        _onSaved?.Invoke(saved);
        await Navigation.PopAsync();
    }
}
