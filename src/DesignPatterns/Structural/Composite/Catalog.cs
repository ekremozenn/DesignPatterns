namespace DesignPatterns.Structural.Composite;

/// <summary>Component: single products and bundles are treated the same way.</summary>
public abstract class CatalogItem(string name)
{
    public string Name { get; } = name;
    public abstract decimal Price { get; }
    public abstract int ItemCount { get; }
}

/// <summary>Leaf.</summary>
public sealed class SingleProduct(string name, decimal price) : CatalogItem(name)
{
    public override decimal Price => price;
    public override int ItemCount => 1;
}

/// <summary>Composite: contains products or other bundles, and applies its own discount.</summary>
public sealed class Bundle(string name, decimal discountRate = 0m) : CatalogItem(name)
{
    private readonly List<CatalogItem> _children = [];

    public Bundle Add(CatalogItem item)
    {
        _children.Add(item);
        return this;
    }

    public IReadOnlyList<CatalogItem> Children => _children;

    public override decimal Price => Math.Round(_children.Sum(c => c.Price) * (1 - discountRate), 2);
    public override int ItemCount => _children.Sum(c => c.ItemCount);
}
