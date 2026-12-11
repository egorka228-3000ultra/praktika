namespace SmartOffice.Models;

// ДЕНЬ 11. ДОПОЛНИТЕЛЬНЫЕ ФУНКЦИИ И ОБРАБОТКА ИСКЛЮЧЕНИЙ
public sealed class ProductNotFoundException : KeyNotFoundException
{
    public ProductNotFoundException(string id)
        : base($"Товар с идентификатором «{id}» не найден.")
    {
    }
}
