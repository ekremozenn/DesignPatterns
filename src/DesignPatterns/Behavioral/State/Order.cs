namespace DesignPatterns.Behavioral.State;

/// <summary>
/// State: the order's behaviour changes with its state. Each state class decides which
/// transitions are allowed, instead of one big switch statement in <see cref="Order"/>.
/// </summary>
public abstract class OrderState
{
    public abstract string Name { get; }
    public virtual OrderState Pay() => throw Invalid("pay");
    public virtual OrderState Ship() => throw Invalid("ship");
    public virtual OrderState Deliver() => throw Invalid("deliver");
    public virtual OrderState Cancel() => throw Invalid("cancel");

    private InvalidOperationException Invalid(string action) => new($"Cannot {action} an order that is {Name}.");
}

public sealed class PendingState : OrderState
{
    public override string Name => "Pending";
    public override OrderState Pay() => new PaidState();
    public override OrderState Cancel() => new CancelledState();
}

public sealed class PaidState : OrderState
{
    public override string Name => "Paid";
    public override OrderState Ship() => new ShippedState();
    public override OrderState Cancel() => new CancelledState(); // refund would happen here
}

public sealed class ShippedState : OrderState
{
    public override string Name => "Shipped";
    public override OrderState Deliver() => new DeliveredState();
}

public sealed class DeliveredState : OrderState
{
    public override string Name => "Delivered";
}

public sealed class CancelledState : OrderState
{
    public override string Name => "Cancelled";
}

/// <summary>Context.</summary>
public sealed class Order
{
    private OrderState _state = new PendingState();
    private readonly List<string> _history = ["Pending"];

    public string Status => _state.Name;
    public IReadOnlyList<string> History => _history;

    public void Pay() => Transition(_state.Pay());
    public void Ship() => Transition(_state.Ship());
    public void Deliver() => Transition(_state.Deliver());
    public void Cancel() => Transition(_state.Cancel());

    private void Transition(OrderState next)
    {
        _state = next;
        _history.Add(next.Name);
    }
}
