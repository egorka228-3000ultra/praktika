using SmartOffice.Interfaces;
using SmartOffice.Models;

namespace SmartOffice.Services;

// ДЕНЬ 9. БИЗНЕС-ЛОГИКА: добавление, поиск, изменение, движение и оценка запасов.
public sealed class StockService : IStockService
{
    private readonly IProductRepository _repository;
    private readonly List<StockOperation> _history = [];

    public StockService(IProductRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public IReadOnlyCollection<Product> GetAllProducts() => _repository.GetAll();

    public Product? FindById(string id) => _repository.FindById(id);

    public IReadOnlyCollection<Product> SearchProducts(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return GetAllProducts();
        var term = query.Trim();
        return _repository.GetAll()
            .Where(product => product.Name.Contains(term, StringComparison.CurrentCultureIgnoreCase)
                || product.Sku.Contains(term, StringComparison.OrdinalIgnoreCase)
                || product.ProductType.Contains(term, StringComparison.CurrentCultureIgnoreCase))
            .ToArray();
    }

    // ДЕНЬ 10. ОСНОВНОЙ ФУНКЦИОНАЛЬНЫЙ МОДУЛЬ: операции каталога и движения запасов.
    public void AddProduct(Product product)
    {
        _repository.Add(product);
        Record("Добавление", product, product.Quantity, "Товар зарегистрирован в каталоге.");
    }

    public void UpdateProduct(string id, string name, decimal unitPrice, int reorderLevel)
    {
        var product = RequireProduct(id);
        product.UpdateDetails(name, unitPrice, reorderLevel);
        Record("Редактирование", product, 0, "Изменены карточка товара и порог запаса.");
    }

    public void RemoveProduct(string id)
    {
        var product = RequireProduct(id);
        if (!_repository.Remove(id))
            throw new ProductNotFoundException(id);
        Record("Удаление", product, product.Quantity, "Товар удалён из каталога.");
    }

    public void ReceiveStock(string id, int quantity)
    {
        var product = RequireProduct(id);
        product.IncreaseStock(quantity);
        Record("Поступление", product, quantity, $"Остаток: {product.Quantity} шт.");
    }

    public void SellStock(string id, int quantity)
    {
        var product = RequireProduct(id);
        product.DecreaseStock(quantity);
        Record("Отпуск", product, quantity, $"Остаток: {product.Quantity} шт.");
    }

    public IReadOnlyCollection<Product> GetLowStockProducts() => _repository.GetAll()
        .Where(product => product.Quantity <= product.ReorderLevel)
        .OrderBy(product => product.Quantity)
        .ToArray();

    public IReadOnlyList<StockOperation> GetOperationHistory() => _history.AsReadOnly();

    public decimal GetInventoryValue() => _repository.GetAll().Sum(product => product.GetInventoryValue());

    public DashboardSummary GetDashboardSummary()
    {
        var products = _repository.GetAll();
        return new DashboardSummary(
            products.Count,
            products.Count(product => product.Quantity <= product.ReorderLevel),
            products.Sum(product => product.Quantity),
            GetInventoryValue(),
            _history.Count);
    }

    private Product RequireProduct(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Укажите идентификатор товара.", nameof(id));
        return _repository.FindById(id.Trim()) ?? throw new ProductNotFoundException(id.Trim());
    }

    private void Record(string operation, Product product, int quantity, string details) =>
        _history.Add(new StockOperation(DateTimeOffset.Now, operation, product.Id, product.Name, quantity, details));
}
