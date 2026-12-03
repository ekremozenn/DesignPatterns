namespace DesignPatterns.Structural.Decorator;

public sealed record Product(int Id, string Name, decimal Price);

public interface IProductRepository
{
    Product? GetById(int id);
}

public sealed class SqlProductRepository : IProductRepository
{
    public int DatabaseCalls { get; private set; }

    public Product? GetById(int id)
    {
        DatabaseCalls++;
        return id > 0 ? new Product(id, $"Product {id}", 100m * id) : null;
    }
}

/// <summary>Decorator: adds caching without changing the repository it wraps.</summary>
public sealed class CachingProductRepository(IProductRepository inner) : IProductRepository
{
    private readonly Dictionary<int, Product?> _cache = [];

    public Product? GetById(int id)
    {
        if (_cache.TryGetValue(id, out var cached))
            return cached;

        return _cache[id] = inner.GetById(id);
    }
}

/// <summary>Decorator: adds logging. Decorators stack: Logging(Caching(Sql)).</summary>
public sealed class LoggingProductRepository(IProductRepository inner, ICollection<string> log) : IProductRepository
{
    public Product? GetById(int id)
    {
        log.Add($"GetById({id}) started");
        var product = inner.GetById(id);
        log.Add($"GetById({id}) -> {(product is null ? "not found" : product.Name)}");
        return product;
    }
}
