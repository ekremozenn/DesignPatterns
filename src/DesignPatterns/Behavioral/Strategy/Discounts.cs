namespace DesignPatterns.Behavioral.Strategy;

public sealed record CartLine(string Sku, decimal UnitPrice, int Quantity)
{
    public decimal Total => UnitPrice * Quantity;
}

/// <summary>Strategy: a family of interchangeable discount algorithms.</summary>
public interface IDiscountStrategy
{
    decimal CalculateDiscount(IReadOnlyList<CartLine> lines);
}

public sealed class NoDiscount : IDiscountStrategy
{
    public decimal CalculateDiscount(IReadOnlyList<CartLine> lines) => 0m;
}

public sealed class PercentageDiscount(decimal percent) : IDiscountStrategy
{
    public decimal CalculateDiscount(IReadOnlyList<CartLine> lines)
        => Math.Round(lines.Sum(l => l.Total) * percent / 100m, 2);
}

/// <summary>"3 al 2 öde": every third unit of the same product is free.</summary>
public sealed class BuyXPayYDiscount(int buy, int pay) : IDiscountStrategy
{
    public decimal CalculateDiscount(IReadOnlyList<CartLine> lines)
        => lines.Sum(l => l.Quantity / buy * (buy - pay) * l.UnitPrice);
}

/// <summary>Fixed amount off when the cart reaches a threshold ("500 TL üzeri 50 TL indirim").</summary>
public sealed class ThresholdDiscount(decimal threshold, decimal amount) : IDiscountStrategy
{
    public decimal CalculateDiscount(IReadOnlyList<CartLine> lines)
        => lines.Sum(l => l.Total) >= threshold ? amount : 0m;
}

/// <summary>Context: uses whichever strategy it is given, and can switch at runtime.</summary>
public sealed class ShoppingCart(IDiscountStrategy discount)
{
    private readonly List<CartLine> _lines = [];

    public IDiscountStrategy Discount { get; set; } = discount;

    public ShoppingCart Add(string sku, decimal unitPrice, int quantity = 1)
    {
        _lines.Add(new CartLine(sku, unitPrice, quantity));
        return this;
    }

    public decimal Subtotal => _lines.Sum(l => l.Total);
    public decimal Total => Subtotal - Discount.CalculateDiscount(_lines);
}
