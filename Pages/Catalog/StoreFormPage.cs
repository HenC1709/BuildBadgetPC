using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Catalog;

internal sealed class StoreFormPage : Screen
{
    private readonly BudgetDatabase _db;
    private readonly Action<Store>? _onSaved;
    private readonly Entry _name = Design.Entry("Nombre de la tienda");
    private readonly Editor _contact = Design.Editor("Teléfono, correo o dirección");
    private readonly Label _nameError = CatalogForm.Error();

    public StoreFormPage(BudgetDatabase db, Action<Store>? onSaved = null) : base("Nueva tienda")
    {
        _db = db;
        _onSaved = onSaved;

        _name.ReturnType = ReturnType.Next;
        _name.Completed += (_, _) => _contact.Focus();
        _name.TextChanged += (_, _) => _nameError.IsVisible = false;
        Content = Design.Form(Design.Primary("Guardar tienda", SaveAsync),
            Design.Card(
                Design.Field("Nombre", _name), _nameError,
                Design.Field("Datos de contacto (opcional)", _contact)));
    }

    private async Task SaveAsync()
    {
        var name = _name.Text?.Trim() ?? "";
        CatalogForm.Show(_nameError, name.Length == 0 ? "Escribe el nombre de la tienda." : null);
        if (name.Length == 0)
        {
            CatalogForm.AnnounceFirstError(_nameError);
            _name.Focus();
            return;
        }

        _name.Unfocus();
        _contact.Unfocus();
        var saved = await _db.AddStoreAsync(name, _contact.Text?.Trim() ?? "");
        _onSaved?.Invoke(saved);
        await Navigation.PopAsync();
    }
}
