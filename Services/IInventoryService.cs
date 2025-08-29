using ProductInventoryManager.Models;

namespace ProductInventoryManager.Services;

public interface IInventoryService
{
    IReadOnlyCollection<Product> GetAll();
    Product? GetById(int id);
    bool Exists(int id);
    void Add(Product product);          // throws if duplicate id
    void Update(Product product);       // throws if not found
    void Remove(int id);                // no-op if not found
    IEnumerable<Product> Search(string term); // by id or name
    int Count();
    decimal TotalValue();
}
