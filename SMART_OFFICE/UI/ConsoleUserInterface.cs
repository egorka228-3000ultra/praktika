using System.Globalization;
using SmartOffice.Interfaces;
using SmartOffice.Models;

namespace SmartOffice.UI;

// ДЕНЬ 12. РУССКОЯЗЫЧНЫЙ КОНСОЛЬНЫЙ ИНТЕРФЕЙС, ДОПУСКАЕМЫЙ МЕТОДИЧКОЙ.
public sealed class ConsoleUserInterface
{
    private readonly IStockService _stock;
    private static readonly CultureInfo RussianCulture = CultureInfo.GetCultureInfo("ru-RU");

    public ConsoleUserInterface(IStockService stock)
    {
        _stock = stock ?? throw new ArgumentNullException(nameof(stock));
    }

    public void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var running = true;
        while (running)
        {
            ShowHeader();
            Console.WriteLine("  1. Главная панель       2. Список товаров      3. Добавить товар");
            Console.WriteLine("  4. Поиск                5. Редактировать       6. Удалить товар");
            Console.WriteLine("  7. Поступление          8. Отпуск              9. История операций");
            Console.WriteLine(" 10. Низкий остаток       11. Другие разделы     0. Выход");
            Console.Write("\nВыберите действие: ");
            var choice = Console.ReadLine();
            try
            {
                switch (choice?.Trim())
                {
                    case "1": ShowDashboard(); break;
                    case "2": ShowProducts(_stock.GetAllProducts(), "Список товаров"); break;
                    case "3": AddProduct(); break;
                    case "4": SearchProducts(); break;
                    case "5": UpdateProduct(); break;
                    case "6": RemoveProduct(); break;
                    case "7": ChangeStock(receive: true); break;
                    case "8": ChangeStock(receive: false); break;
                    case "9": ShowHistory(); break;
                    case "10": ShowProducts(_stock.GetLowStockProducts(), "Товары с низким остатком"); break;
                    case "11": ShowAdditionalModules(); break;
                    case "0": running = false; break;
                    case null: running = false; break;
                    default: Console.WriteLine("Введите номер действия из меню."); break;
                }
            }
            catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or ProductNotFoundException or OverflowException)
            {
                Console.WriteLine($"\nОперация не выполнена: {exception.Message}");
            }

            if (running)
                Pause();
        }

        Console.WriteLine("\nРабота SMART OFFICE завершена. До свидания!");
    }

    private static void ShowHeader()
    {
        if (!Console.IsOutputRedirected)
            Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║       SMART OFFICE  |  УПРАВЛЕНИЕ ТОРГОВОЙ КОМПАНИЕЙ       ║");
        Console.WriteLine("║                    СКЛАД И ТОВАРЫ                            ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
    }

    private void ShowDashboard()
    {
        var summary = _stock.GetDashboardSummary();
        Console.WriteLine("\nГЛАВНАЯ ПАНЕЛЬ");
        Console.WriteLine($"Карточек товаров:       {summary.ProductCount}");
        Console.WriteLine($"Единиц на складе:       {summary.TotalUnits}");
        Console.WriteLine($"Стоимость запасов:      {summary.InventoryValue.ToString("N2", RussianCulture)} ₸");
        Console.WriteLine($"Требуют пополнения:     {summary.LowStockCount}");
        Console.WriteLine($"Операций за сеанс:      {summary.OperationCount}");
        if (summary.LowStockCount > 0)
            Console.WriteLine("Внимание: откройте пункт 10, чтобы проверить критические остатки.");
    }

    private static void ShowProducts(IEnumerable<Product> products, string title)
    {
        Console.WriteLine($"\n{title}");
        Console.WriteLine(new string('─', 105));
        Console.WriteLine($"{"ID",-10} {"Артикул",-13} {"Наименование",-31} {"Тип",-20} {"Цена, ₸",12} {"Остаток",9} {"Порог",7}");
        Console.WriteLine(new string('─', 105));
        var items = products.ToArray();
        foreach (var product in items)
            Console.WriteLine($"{product.Id,-10} {product.Sku,-13} {Clip(product.Name, 30),-31} {product.ProductType,-20} {product.UnitPrice.ToString("N2", RussianCulture),12} {product.Quantity,9} {product.ReorderLevel,7}");
        if (items.Length == 0)
            Console.WriteLine("Записи не найдены.");
        Console.WriteLine(new string('─', 105));
    }

    private void AddProduct()
    {
        Console.WriteLine("\nНОВЫЙ ТОВАР");
        var id = ReadRequired("Идентификатор (например P-1006): ");
        var sku = ReadRequired("Артикул: ");
        var name = ReadRequired("Наименование: ");
        var price = ReadDecimal("Цена, ₸: ");
        var quantity = ReadInt("Количество: ");
        var threshold = ReadInt("Порог низкого остатка: ");
        _stock.AddProduct(new StandardProduct(id, sku, name, price, quantity, threshold));
        Console.WriteLine("Товар добавлен.");
    }

    private void SearchProducts()
    {
        var query = ReadRequired("Введите название, артикул или тип товара: ");
        ShowProducts(_stock.SearchProducts(query), $"Результаты поиска: «{query}»");
    }

    private void UpdateProduct()
    {
        var id = ReadRequired("ID товара для редактирования: ");
        var current = _stock.FindById(id) ?? throw new ProductNotFoundException(id);
        Console.WriteLine($"Текущие данные: {current.Name}; {current.UnitPrice.ToString("N2", RussianCulture)} ₸; порог {current.ReorderLevel}");
        _stock.UpdateProduct(id, ReadRequired("Новое наименование: "), ReadDecimal("Новая цена, ₸: "), ReadInt("Новый порог остатка: "));
        Console.WriteLine("Карточка товара обновлена.");
    }

    private void RemoveProduct()
    {
        var id = ReadRequired("ID товара для удаления: ");
        _stock.RemoveProduct(id);
        Console.WriteLine("Товар удалён из каталога; запись сохранена в истории.");
    }

    private void ChangeStock(bool receive)
    {
        var id = ReadRequired("ID товара: ");
        var quantity = ReadInt(receive ? "Количество поступления: " : "Количество отпуска: ");
        if (receive)
            _stock.ReceiveStock(id, quantity);
        else
            _stock.SellStock(id, quantity);
        Console.WriteLine(receive ? "Поступление зарегистрировано." : "Отпуск зарегистрирован.");
    }

    private void ShowHistory()
    {
        Console.WriteLine("\nИСТОРИЯ ОПЕРАЦИЙ");
        var operations = _stock.GetOperationHistory();
        foreach (var item in operations.Reverse())
            Console.WriteLine($"{item.OccurredAt.ToLocalTime():dd.MM.yyyy HH:mm} | {item.Operation,-14} | {item.ProductName} | {item.Quantity} шт. | {item.Details}");
        if (operations.Count == 0)
            Console.WriteLine("Операций пока нет. История ведётся в памяти в течение сеанса.");
    }

    private void ShowAdditionalModules()
    {
        Console.WriteLine("\nРАЗДЕЛЫ SMART OFFICE");
        Console.WriteLine("CRM и клиенты · Финансы · Персонал · Проекты и задачи");
        Console.WriteLine("Электронный документооборот · Аналитика и отчёты · Настройки");
        Console.WriteLine("Эти разделы представлены функциональной картой проекта; выбранный складской модуль реализован полностью.");
    }

    private static string ReadRequired(string prompt)
    {
        Console.Write(prompt);
        var value = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Значение обязательно для заполнения.");
        return value.Trim();
    }

    private static decimal ReadDecimal(string prompt)
    {
        Console.Write(prompt);
        var text = Console.ReadLine();
        if (!decimal.TryParse(text, NumberStyles.Number, RussianCulture, out var value) || value <= 0)
            throw new ArgumentException("Введите положительное число; десятичный разделитель — запятая.");
        return value;
    }

    private static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        var text = Console.ReadLine();
        if (!int.TryParse(text, NumberStyles.Integer, RussianCulture, out var value) || value < 0)
            throw new ArgumentException("Введите целое неотрицательное число.");
        return value;
    }

    private static string Clip(string value, int width) => value.Length <= width ? value : value[..(width - 1)] + "…";

    private static void Pause()
    {
        Console.WriteLine("\nНажмите Enter, чтобы продолжить.");
        Console.ReadLine();
    }
}
