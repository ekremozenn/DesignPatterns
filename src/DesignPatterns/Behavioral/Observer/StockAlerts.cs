namespace DesignPatterns.Behavioral.Observer;

public sealed record PriceChanged(string Sku, decimal OldPrice, decimal NewPrice);

/// <summary>
/// Subject built on .NET's own <see cref="IObservable{T}"/> / <see cref="IObserver{T}"/>.
/// Observers subscribe and get notified of every price change; disposing the subscription unsubscribes.
/// </summary>
public sealed class ProductPriceTracker : IObservable<PriceChanged>
{
    private readonly List<IObserver<PriceChanged>> _observers = [];
    private readonly Dictionary<string, decimal> _prices = [];

    public IDisposable Subscribe(IObserver<PriceChanged> observer)
    {
        _observers.Add(observer);
        return new Unsubscriber(_observers, observer);
    }

    public void SetPrice(string sku, decimal price)
    {
        var old = _prices.GetValueOrDefault(sku);
        _prices[sku] = price;
        if (old != price)
        {
            foreach (var observer in _observers.ToArray())
                observer.OnNext(new PriceChanged(sku, old, price));
        }
    }

    private sealed class Unsubscriber(List<IObserver<PriceChanged>> observers, IObserver<PriceChanged> observer) : IDisposable
    {
        public void Dispose() => observers.Remove(observer);
    }
}

/// <summary>Notifies a customer when a product on their wishlist gets cheaper.</summary>
public sealed class PriceDropNotifier(string customer, string watchedSku) : IObserver<PriceChanged>
{
    public List<string> Messages { get; } = [];

    public void OnNext(PriceChanged change)
    {
        if (change.Sku == watchedSku && change.NewPrice < change.OldPrice)
            Messages.Add($"{customer}: {change.Sku} dropped from {change.OldPrice} to {change.NewPrice}");
    }

    public void OnError(Exception error) { }
    public void OnCompleted() { }
}

/// <summary>Writes every change to an audit log.</summary>
public sealed class PriceAuditLog : IObserver<PriceChanged>
{
    public List<PriceChanged> Entries { get; } = [];

    public void OnNext(PriceChanged change) => Entries.Add(change);
    public void OnError(Exception error) { }
    public void OnCompleted() { }
}
