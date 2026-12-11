namespace SmartOffice.Models;

// ДЕНЬ 6. НАСЛЕДОВАНИЕ И ИЕРАРХИЯ КЛАССОВ
public sealed class StandardProduct : Product
{
    public StandardProduct(string id, string sku, string name, decimal unitPrice, int quantity, int reorderLevel)
        : base(id, sku, name, unitPrice, quantity, reorderLevel)
    {
    }

    public override string ProductType => "Обычный товар";
}
