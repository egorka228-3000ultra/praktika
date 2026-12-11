using SmartOffice.Data;
using SmartOffice.Models;
using SmartOffice.Services;

namespace SmartOffice.Tests;

// ДЕНЬ 13. ТЕСТИРОВАНИЕ И ОТЛАДКА: исполняемые проверки без внешних тестовых пакетов.
public static class SmokeTests
{
    public static int Run(string? selectedCase = null)
    {
        (string Name, Action Test)[] cases =
        [
            ("Добавление и просмотр товара", AddAndList),
            ("Запрет повторного идентификатора", DuplicateIdRejected),
            ("Проверка положительной цены", InvalidPriceRejected),
            ("Проверка неотрицательного остатка", NegativeQuantityRejected),
            ("Учёт поступления", ReceiveStock),
            ("Учёт отпуска", SellStock),
            ("Запрет отпуска сверх остатка", OversellRejected),
            ("Поиск по названию и артикулу", Search),
            ("Редактирование карточки товара", UpdateProduct),
            ("Атомарный отказ при некорректном редактировании", UpdateIsAtomicWhenPriceInvalid),
            ("Обработка отсутствующего товара", MissingProductRejected),
            ("Удаление товара", RemoveProduct),
            ("Контроль низкого остатка", LowStock),
            ("Расчёт стоимости запасов", InventoryValue),
            ("Запись операций в историю", OperationHistory),
            ("Расчёт показателей панели", DashboardSummary)
        ];

        var selectedCases = string.IsNullOrWhiteSpace(selectedCase)
            ? cases
            : cases.Where(testCase => string.Equals(testCase.Name, selectedCase, StringComparison.Ordinal)).ToArray();
        if (selectedCases.Length == 0)
        {
            Console.Error.WriteLine($"Тест «{selectedCase}» не найден. Название должно точно совпадать с одним из сценариев SmokeTests.");
            return 2;
        }

        var passed = 0;
        Console.WriteLine("SMART OFFICE — автоматические проверки складского модуля\n");
        foreach (var (name, test) in selectedCases)
        {
            try
            {
                test();
                passed++;
                Console.WriteLine($"[УСПЕХ] {name}");
            }
            catch (Exception exception)
            {
                Console.WriteLine($"[ОШИБКА] {name}: {exception.Message}");
            }
        }

        Console.WriteLine($"\nИтого: {passed}/{selectedCases.Length} проверок пройдено.");
        return passed == selectedCases.Length ? 0 : 1;
    }

    private static void AddAndList()
    {
        var service = CreateService();
        service.AddProduct(NewProduct());
        Assert(service.GetAllProducts().Count == 1, "Товар не появился в списке.");
    }

    private static void DuplicateIdRejected()
    {
        var service = CreateService();
        service.AddProduct(NewProduct());
        AssertThrows<InvalidOperationException>(() => service.AddProduct(NewProduct()));
    }

    private static void InvalidPriceRejected() => AssertThrows<ArgumentOutOfRangeException>(
        () => new StandardProduct("X", "SKU-X", "Тест", 0, 1, 0));

    private static void NegativeQuantityRejected() => AssertThrows<ArgumentOutOfRangeException>(
        () => new StandardProduct("X", "SKU-X", "Тест", 1, -1, 0));

    private static void ReceiveStock()
    {
        var service = CreateService();
        service.AddProduct(NewProduct());
        service.ReceiveStock("T-1", 4);
        Assert(service.FindById("T-1")?.Quantity == 9, "Остаток после поступления неверен.");
    }

    private static void SellStock()
    {
        var service = CreateService();
        service.AddProduct(NewProduct());
        service.SellStock("T-1", 3);
        Assert(service.FindById("T-1")?.Quantity == 2, "Остаток после отпуска неверен.");
    }

    private static void OversellRejected()
    {
        var service = CreateService();
        service.AddProduct(NewProduct());
        AssertThrows<InvalidOperationException>(() => service.SellStock("T-1", 6));
    }

    private static void Search()
    {
        var service = CreateService();
        service.AddProduct(NewProduct());
        Assert(service.SearchProducts("карандаш").Count == 1, "Поиск по названию не сработал.");
        Assert(service.SearchProducts("SKU-T1").Count == 1, "Поиск по артикулу не сработал.");
    }

    private static void UpdateProduct()
    {
        var service = CreateService();
        service.AddProduct(NewProduct());
        service.UpdateProduct("T-1", "Карандаш HB", 150m, 3);
        Assert(service.FindById("T-1") is { Name: "Карандаш HB", UnitPrice: 150m, ReorderLevel: 3 }, "Изменения не сохранены.");
    }

    private static void UpdateIsAtomicWhenPriceInvalid()
    {
        var service = CreateService();
        service.AddProduct(NewProduct());
        AssertThrows<ArgumentOutOfRangeException>(() => service.UpdateProduct("T-1", "Изменённый карандаш", 0, 1));
        Assert(service.FindById("T-1") is { Name: "Карандаш", UnitPrice: 150m, ReorderLevel: 5 }, "Ошибка оставила частично изменённую карточку.");
    }

    private static void MissingProductRejected()
    {
        var service = CreateService();
        AssertThrows<ProductNotFoundException>(() => service.RemoveProduct("UNKNOWN"));
    }

    private static void RemoveProduct()
    {
        var service = CreateService();
        service.AddProduct(NewProduct());
        service.RemoveProduct("T-1");
        Assert(service.GetAllProducts().Count == 0, "Товар остался в каталоге.");
    }

    private static void LowStock()
    {
        var service = CreateService();
        service.AddProduct(NewProduct());
        Assert(service.GetLowStockProducts().Count == 1, "Товар ниже порога не найден.");
    }

    private static void InventoryValue()
    {
        var service = CreateService();
        service.AddProduct(NewProduct());
        Assert(service.GetInventoryValue() == 750m, "Итоговая стоимость запасов рассчитана неверно.");
    }

    private static void OperationHistory()
    {
        var service = CreateService();
        service.AddProduct(NewProduct());
        service.ReceiveStock("T-1", 1);
        Assert(service.GetOperationHistory().Count == 2, "История не содержит обе операции.");
    }

    private static void DashboardSummary()
    {
        var service = CreateService();
        service.AddProduct(NewProduct());
        var summary = service.GetDashboardSummary();
        Assert(summary is { ProductCount: 1, TotalUnits: 5, LowStockCount: 1, InventoryValue: 750m, OperationCount: 1 }, "Показатели панели не совпадают.");
    }

    private static StockService CreateService() => new(new InMemoryProductRepository());

    private static StandardProduct NewProduct() => new("T-1", "SKU-T1", "Карандаш", 150m, 5, 5);

    private static void Assert(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static void AssertThrows<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }
        throw new InvalidOperationException($"Ожидалось исключение {typeof(TException).Name}.");
    }
}
