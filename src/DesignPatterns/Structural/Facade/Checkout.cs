namespace DesignPatterns.Structural.Facade;

// Subsystems with their own APIs.
public sealed class InventoryService
{
    private readonly Dictionary<string, int> _stock = new() { ["KEYBOARD"] = 5, ["MOUSE"] = 0 };

    public bool IsInStock(string sku, int quantity) => _stock.GetValueOrDefault(sku) >= quantity;
    public void Reserve(string sku, int quantity) => _stock[sku] -= quantity;
    public void Release(string sku, int quantity) => _stock[sku] += quantity;
    public int StockOf(string sku) => _stock.GetValueOrDefault(sku);
}

public sealed class PaymentService
{
    public bool Charge(string customerId, decimal amount) => amount <= 10_000m;
}

public sealed class ShippingService
{
    public string CreateShipment(string customerId, string sku) => $"SHP-{customerId}-{sku}";
}

public sealed class NotificationService
{
    public List<string> Sent { get; } = [];
    public void Notify(string customerId, string message) => Sent.Add($"{customerId}: {message}");
}

public sealed record CheckoutResult(bool Success, string Message, string? TrackingNumber = null);

/// <summary>
/// Facade: one simple method hides the order of calls, the rollback and the error handling
/// across four subsystems.
/// </summary>
public sealed class CheckoutFacade(
    InventoryService inventory, PaymentService payment, ShippingService shipping, NotificationService notifications)
{
    public CheckoutResult PlaceOrder(string customerId, string sku, int quantity, decimal unitPrice)
    {
        if (!inventory.IsInStock(sku, quantity))
            return new(false, "Out of stock");

        inventory.Reserve(sku, quantity);

        if (!payment.Charge(customerId, unitPrice * quantity))
        {
            inventory.Release(sku, quantity); // compensate
            return new(false, "Payment declined");
        }

        var tracking = shipping.CreateShipment(customerId, sku);
        notifications.Notify(customerId, $"Your order is on its way. Tracking: {tracking}");
        return new(true, "Order placed", tracking);
    }
}
