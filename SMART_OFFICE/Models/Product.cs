namespace SmartOffice.Models;

// ДЕНЬ 4. КЛАССЫ, ОБЪЕКТЫ, СВОЙСТВА, МЕТОДЫ И КОНСТРУКТОРЫ
// ДЕНЬ 5. ИНКАПСУЛЯЦИЯ И УПРАВЛЕНИЕ ДАННЫМИ
// ДЕНЬ 7. ПОЛИМОРФИЗМ И АБСТРАКТНЫЕ КЛАССЫ
public abstract class Product
{
    private string _name;
    private decimal _unitPrice;
    private int _quantity;
    private int _reorderLevel;

    protected Product(string id, string sku, string name, decimal unitPrice, int quantity, int reorderLevel)
    {
        Id = Required(id, nameof(id));
        Sku = Required(sku, nameof(sku));
        _name = Required(name, nameof(name));
        UnitPrice = unitPrice;
        Quantity = quantity;
        ReorderLevel = reorderLevel;
    }

    public string Id { get; }
    public string Sku { get; }

    public string Name
    {
        get => _name;
        set => _name = Required(value, nameof(value));
    }

    public decimal UnitPrice
    {
        get => _unitPrice;
        set
        {Ы
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Цена должна быть больше нуля.");
            _unitPrice = value;
        }
    }

    public int Quantity
    {
        get => _quantity;
        private set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Количество не может быть отрицательным.");
            _quantity = value;
        }
    }

    public int ReorderLevel
    {
        get => _reorderLevel;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Порог остатка не может быть отрицательным.");
            _reorderLevel = value;
        }
    }

    public abstract string ProductType { get; }

    public virtual decimal GetInventoryValue() => UnitPrice * Quantity;

    public void UpdateDetails(string name, decimal unitPrice, int reorderLevel)
    {
        var validatedName = Required(name, nameof(name));
        if (unitPrice <= 0)
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Цена должна быть больше нуля.");
        if (reorderLevel < 0)
            throw new ArgumentOutOfRangeException(nameof(reorderLevel), "Порог остатка не может быть отрицательным.");

        _name = validatedName;
        _unitPrice = unitPrice;
        _reorderLevel = reorderLevel;
    }

    public void IncreaseStock(int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Поступление должно быть больше нуля.");
        Quantity = checked(Quantity + amount);
    }

    public void DecreaseStock(int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Количество списания должно быть больше нуля.");
        if (amount > Quantity)
            throw new InvalidOperationException($"Недостаточно товара «{Name}»: в наличии {Quantity} шт.");
        Quantity -= amount;
    }

    protected static string Required(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Поле не может быть пустым.", parameterName);
        return value.Trim();
    }
}
