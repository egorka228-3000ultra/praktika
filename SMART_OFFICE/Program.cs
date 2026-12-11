using SmartOffice.Data;
using SmartOffice.Services;
using SmartOffice.Tests;
using SmartOffice.UI;

// ДЕНЬ 1. АНАЛИЗ ПРЕДМЕТНОЙ ОБЛАСТИ И КОНЦЕПЦИЯ SMART OFFICE
// ДЕНЬ 2. ТЕХНИЧЕСКОЕ ЗАДАНИЕ И ФУНКЦИОНАЛЬНЫЕ ТРЕБОВАНИЯ
// ДЕНЬ 12. ИНТЕГРАЦИЯ КОМПОНЕНТОВ И ПОЛЬЗОВАТЕЛЬСКОГО ИНТЕРФЕЙСА
// ДЕНЬ 14. ЗАВЕРШЕНИЕ ПРОЕКТА И ОФОРМЛЕНИЕ ДОКУМЕНТАЦИИ
// Точка входа связывает слой данных, сервис бизнес-логики и консольный интерфейс.
var testCaseArgument = Array.FindIndex(args, argument => string.Equals(argument, "--test-case", StringComparison.OrdinalIgnoreCase));
if (testCaseArgument >= 0)
{
    if (testCaseArgument + 1 >= args.Length)
    {
        Console.Error.WriteLine("После --test-case укажите точное название теста.");
        return 2;
    }

    return SmokeTests.Run(args[testCaseArgument + 1]);
}

if (args.Contains("--test", StringComparer.OrdinalIgnoreCase))
{
    return SmokeTests.Run();
}

try
{
    var repository = DemoData.CreateRepository();
    var stockService = new StockService(repository);
    // ДЕНЬ 15. ДЕМОНСТРАЦИЯ И ПОДГОТОВКА К ЗАЩИТЕ ПРОЕКТА
    new ConsoleUserInterface(stockService).Run();
    return 0;
}
catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine($"Не удалось запустить приложение: {exception.Message}");
    return 1;
}
