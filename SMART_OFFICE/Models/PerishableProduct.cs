namespace SmartOffice.Models;

// ДЕНЬ 6. НАСЛЕДОВАНИЕ И ИЕРАРХИЯ КЛАССОВ
// ДЕНЬ 7. ПОЛИМОРФИЗМ: переопределение расчёта стоимости скоропортящегося товара.
public sealed class PerishableProduct : Product
{
    public PerishableProduct(string id, string sku, string name, decimal unitPrice, int quantity, int reorderLevel, DateOnly expirationDate)
        : base(id, sku, name, unitPrice, quantity, reorderLevel)
    {
        if (expirationDate < DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentOutOfRangeException(nameof(expirationDate), "Срок годности не может быть в прошлом.");
        ExpirationDate = expirationDate;
    }

    public DateOnly ExpirationDate { get; }
    public override string ProductType => "Скоропортящийся";

    public override decimal GetInventoryValue()
    {
        var baseValue = base.GetInventoryValue();
        return ExpirationDate <= DateOnly.FromDateTime(DateTime.Today).AddDays(3)
            ? decimal.Round(baseValue * 0.9m, 2)
            : baseValue;
    }
}
