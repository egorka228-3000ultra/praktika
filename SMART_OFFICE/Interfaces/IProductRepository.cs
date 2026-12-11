using SmartOffice.Models;

namespace SmartOffice.Interfaces;

// ДЕНЬ 8. ИНТЕРФЕЙСЫ И ВЗАИМОДЕЙСТВИЕ КЛАССОВ
public interface IProductRepository
{
    IReadOnlyCollection<Product> GetAll();
    Product? FindById(string id);
    void Add(Product product);
    bool Remove(string id);
}
