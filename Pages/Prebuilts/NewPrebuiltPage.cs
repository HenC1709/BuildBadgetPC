using BuildBudget.Data;
using BuildBudget.Ui;

namespace BuildBudget.Pages.Prebuilts;

internal sealed class NewPrebuiltPage : Screen
{
    private readonly BudgetDatabase _database;
    private readonly Entry _name = Design.Entry("Ej. Equipo Ryzen 5");
    private readonly Editor _specifications = Design.Editor("Ej. Ryzen 5, 16 GB de RAM, SSD de 1 TB");
    private readonly Entry _price = Design.Entry("Ej. 2890000", Keyboard.Numeric);

    public NewPrebuiltPage(BudgetDatabase database) : base("Registrar PC prearmada")
    {
        _database = database;
        Content = Design.Form(Design.Primary("Guardar PC prearmada", SaveAsync),
            Design.Card(
                Design.Field("Nombre del equipo", _name),
                Design.Field("Precio total (COP)", _price),
                Design.Field("Especificaciones", _specifications)));
    }

    private async Task SaveAsync()
    {
        var name = _name.Text?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            await ShowErrorAsync("Escribe un nombre para la PC prearmada.");
            return;
        }

        var specs = _specifications.Text?.Trim();
        if (string.IsNullOrEmpty(specs))
        {
            await ShowErrorAsync("Agrega las especificaciones del equipo.");
            return;
        }

        if (!Design.TryCop(_price.Text, out var price) || price <= 0)
        {
            await ShowErrorAsync("Escribe un precio total mayor que cero en pesos colombianos.");
            return;
        }

        await _database.AddPrebuiltAsync(name, specs, price);
        await Navigation.PopAsync();
    }
}
