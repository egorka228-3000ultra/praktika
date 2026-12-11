using SmartOffice.Interfaces;
using SmartOffice.Models;

namespace SmartOffice.Data;

// ДЕНЬ 3. СЛОЙ ДАННЫХ: демонстрационные объекты хранятся в коллекции в памяти.
public sealed class InMemoryProductRepository : IProductRepository
{
    private readonly Dictionary<string, Product> _products = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<Product> GetAll() => _products.Values.ToArray();

    public Product? FindById(string id) => _products.GetValueOrDefault(id);

    public void Add(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (!_products.TryAdd(product.Id, product))
            throw new InvalidOperationException($"Товар с идентификатором «{product.Id}» уже существует.");
    }

    public bool Remove(string id) => _products.Remove(id);
}
