using SmartOffice.Models;

namespace SmartOffice.Interfaces;

// ДЕНЬ 8. КОНТРАКТ СКЛАДСКОГО СЕРВИСА ДЛЯ ПОЛЬЗОВАТЕЛЬСКОГО ИНТЕРФЕЙСА.
public interface IStockService
{
    IReadOnlyCollection<Product> GetAllProducts();
    Product? FindById(string id);
    IReadOnlyCollection<Product> SearchProducts(string query);
    void AddProduct(Product product);
    void UpdateProduct(string id, string name, decimal unitPrice, int reorderLevel);
    void RemoveProduct(string id);
    void ReceiveStock(string id, int quantity);
    void SellStock(string id, int quantity);
    IReadOnlyCollection<Product> GetLowStockProducts();
    IReadOnlyList<StockOperation> GetOperationHistory();
    decimal GetInventoryValue();
    DashboardSummary GetDashboardSummary();
}
