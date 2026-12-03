using DesignPatterns.Behavioral.ChainOfResponsibility;
using DesignPatterns.Behavioral.Command;
using DesignPatterns.Behavioral.Observer;
using DesignPatterns.Behavioral.State;
using DesignPatterns.Behavioral.Strategy;
using DesignPatterns.Behavioral.TemplateMethod;

namespace DesignPatterns.Tests.Behavioral;

public class StrategyTests
{
    [Theory]
    [InlineData("none", 1_300)]
    [InlineData("percent", 1_170)]
    [InlineData("3for2", 1_200)]
    [InlineData("threshold", 1_250)]
    public void Cart_total_depends_on_the_strategy(string strategy, decimal expected)
    {
        IDiscountStrategy discount = strategy switch
        {
            "percent" => new PercentageDiscount(10),
            "3for2" => new BuyXPayYDiscount(buy: 3, pay: 2),
            "threshold" => new ThresholdDiscount(threshold: 500, amount: 50),
            _ => new NoDiscount(),
        };

        var cart = new ShoppingCart(discount)
            .Add("PEN", 100m, quantity: 3)
            .Add("BAG", 1_000m);

        Assert.Equal(expected, cart.Total);
    }

    [Fact]
    public void Strategy_can_be_swapped_at_runtime()
    {
        var cart = new ShoppingCart(new NoDiscount()).Add("BAG", 1_000m);
        cart.Discount = new PercentageDiscount(20);
        Assert.Equal(800m, cart.Total);
    }
}

public class ObserverTests
{
    [Fact]
    public void Subscribers_are_notified_until_they_unsubscribe()
    {
        var tracker = new ProductPriceTracker();
        var notifier = new PriceDropNotifier("Ayşe", "PHONE");
        var audit = new PriceAuditLog();

        using (tracker.Subscribe(notifier))
        using (tracker.Subscribe(audit))
        {
            tracker.SetPrice("PHONE", 30_000m);
            tracker.SetPrice("PHONE", 27_500m);
            tracker.SetPrice("PHONE", 27_500m); // no change, no notification
        }

        tracker.SetPrice("PHONE", 20_000m); // after unsubscribing

        Assert.Equal(["Ayşe: PHONE dropped from 30000 to 27500"], notifier.Messages);
        Assert.Equal(2, audit.Entries.Count);
    }
}

public class CommandTests
{
    [Fact]
    public void Commands_can_be_undone_and_redone()
    {
        var editor = new Editor();
        editor.Type("Merhaba");
        editor.Type(" dünya");
        editor.Delete(0, 7);
        Assert.Equal(" dünya", editor.Document.ToString());

        editor.Undo();
        Assert.Equal("Merhaba dünya", editor.Document.ToString());

        editor.Undo();
        Assert.Equal("Merhaba", editor.Document.ToString());

        editor.Redo();
        Assert.Equal("Merhaba dünya", editor.Document.ToString());
    }

    [Fact]
    public void A_new_command_clears_the_redo_history()
    {
        var editor = new Editor();
        editor.Type("a");
        editor.Undo();
        editor.Type("b");
        Assert.False(editor.Redo());
        Assert.Equal("b", editor.Document.ToString());
    }
}

public class ChainOfResponsibilityTests
{
    private static readonly Approver Chain = BuildChain();

    private static Approver BuildChain()
    {
        var lead = new TeamLead();
        lead.SetNext(new Manager()).SetNext(new Director());
        return lead;
    }

    [Theory]
    [InlineData(500, true, "Team Lead")]
    [InlineData(7_500, true, "Manager")]
    [InlineData(50_000, true, "Director")]
    [InlineData(250_000, false, "Nobody (limit exceeded)")]
    public void Each_request_goes_to_the_first_handler_that_can_approve_it(decimal amount, bool approved, string by)
        => Assert.Equal(new ApprovalResult(approved, by), Chain.Handle(new Expense("Ali", amount, "Travel")));
}

public class StateTests
{
    [Fact]
    public void Happy_path_moves_through_every_state()
    {
        var order = new Order();
        order.Pay();
        order.Ship();
        order.Deliver();

        Assert.Equal("Delivered", order.Status);
        Assert.Equal(["Pending", "Paid", "Shipped", "Delivered"], order.History);
    }

    [Fact]
    public void Invalid_transitions_are_rejected_by_the_current_state()
    {
        var order = new Order();
        Assert.Throws<InvalidOperationException>(order.Ship);

        order.Pay();
        order.Ship();
        var ex = Assert.Throws<InvalidOperationException>(order.Cancel);
        Assert.Equal("Cannot cancel an order that is Shipped.", ex.Message);
    }
}

public class TemplateMethodTests
{
    private static readonly SalesRow[] Rows = [new("Klavye", 2, 2_000m), new("Mouse, kablosuz", 3, 1_500.5m)];

    [Fact]
    public void Csv_exporter_fills_in_the_steps()
        => Assert.Equal(
            "Product,Quantity,Revenue\r\nKlavye,2,2000.00\r\n\"Mouse, kablosuz\",3,1500.50".Replace("\r\n", Environment.NewLine),
            new CsvReportExporter().Export("Sales", Rows));

    [Fact]
    public void Markdown_exporter_uses_the_footer_hook()
    {
        var report = new MarkdownReportExporter().Export("Sales", Rows);
        Assert.StartsWith("## Sales", report);
        Assert.EndsWith("| **Total** | **5** | **3500.50** |", report);
    }
}
