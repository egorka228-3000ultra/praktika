using SmartOffice.Models;

namespace SmartOffice.Data;

// ДЕНЬ 4. СОЗДАНИЕ ОБЪЕКТОВ С НАЧАЛЬНЫМИ ЗНАЧЕНИЯМИ ЧЕРЕЗ КОНСТРУКТОРЫ.
public static class DemoData
{
    public static InMemoryProductRepository CreateRepository()
    {
        var repository = new InMemoryProductRepository();
        repository.Add(new StandardProduct("P-1001", "SKU-1001", "Бумага офисная A4", 2450m, 18, 5));
        repository.Add(new StandardProduct("P-1002", "SKU-1002", "Ручка шариковая синяя", 180m, 42, 10));
        repository.Add(new StandardProduct("P-1003", "SKU-1003", "Картридж для принтера", 12900m, 4, 3));
        repository.Add(new PerishableProduct("P-1004", "SKU-1004", "Кофе в зёрнах 1 кг", 7800m, 7, 4, DateOnly.FromDateTime(DateTime.Today).AddDays(120)));
        repository.Add(new StandardProduct("P-1005", "SKU-1005", "Папка-регистратор", 920m, 2, 5));
        return repository;
    }
}
