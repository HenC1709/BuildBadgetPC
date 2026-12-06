using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Catalog;

internal sealed class StoreFormPage : Screen
{
    private readonly BudgetDatabase _db;
    private readonly Action<Store>? _onSaved;
    private readonly Entry _name = Design.Entry("Nombre de la tienda");
    private readonly Editor _contact = Design.Editor("Teléfono, correo o dirección");

    public StoreFormPage(BudgetDatabase db, Action<Store>? onSaved = null) : base("Nueva tienda")
    {
        _db = db;
        _onSaved = onSaved;

        Content = Design.Body(
            Design.Card(
                Design.Field("Nombre"), _name,
                Design.Field("Datos de contacto (opcional)"), _contact),
            Design.Primary("Guardar tienda", SaveAsync));
    }

    private async Task SaveAsync()
    {
        var name = _name.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(name))
        {
            await ShowErrorAsync("Escribe el nombre de la tienda.");
            return;
        }

        var saved = await _db.AddStoreAsync(name, _contact.Text?.Trim() ?? "");
        _onSaved?.Invoke(saved);
        await Navigation.PopAsync();
    }
}
