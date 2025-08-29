using System.Collections.Concurrent;
using ProductInventoryManager.Models;

namespace ProductInventoryManager.Services;

public class InventoryService : IInventoryService
{
    private readonly ConcurrentDictionary<int, Product> _store = new();

    public InventoryService()
    {
        // seed 10 items
        var seed = new[]
        {
            new Product { ProductID = 101, Name = "Laptop",       Price = 5000m },
            new Product { ProductID = 102, Name = "JBL Speaker",  Price = 8000m },
            new Product { ProductID = 103, Name = "Tablet",       Price = 2300m },
            new Product { ProductID = 104, Name = "Mouse",        Price = 250m  },
            new Product { ProductID = 105, Name = "Keyboard",     Price = 650m  },
            new Product { ProductID = 106, Name = "Headset",      Price = 1200m },
            new Product { ProductID = 107, Name = "Monitor",      Price = 3500m },
            new Product { ProductID = 108, Name = "Webcam",       Price = 900m  },
            new Product { ProductID = 109, Name = "USB Hub",      Price = 300m  },
            new Product { ProductID = 110, Name = "Power Bank",   Price = 700m  }
        };
        foreach (var p in seed) _store.TryAdd(p.ProductID, p);
    }

    public IReadOnlyCollection<Product> GetAll() => _store.Values.OrderBy(p => p.ProductID).ToList();
    public Product? GetById(int id) => _store.TryGetValue(id, out var p) ? p : null;
    public bool Exists(int id) => _store.ContainsKey(id);

    public void Add(Product product)
    {
        if (!_store.TryAdd(product.ProductID, product))
            throw new InvalidOperationException("ProductID already exists");
    }

    public void Update(Product product)
    {
        if (!_store.ContainsKey(product.ProductID))
            throw new KeyNotFoundException("Product not found");
        _store[product.ProductID] = product;
    }

    public void Remove(int id) => _store.TryRemove(id, out _);

    public IEnumerable<Product> Search(string term)
    {
        term = term?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(term)) return GetAll();

        var isId = int.TryParse(term, out var id);
        return _store.Values.Where(p =>
            (isId && p.ProductID == id) ||
            p.Name.Contains(term, StringComparison.OrdinalIgnoreCase))
            .OrderBy(p => p.ProductID);
    }

    public int Count() => _store.Count;
    public decimal TotalValue() => _store.Values.Sum(p => p.Price);
}
