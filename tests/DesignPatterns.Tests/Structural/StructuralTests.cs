using DesignPatterns.Structural.Adapter;
using DesignPatterns.Structural.Composite;
using DesignPatterns.Structural.Decorator;
using DesignPatterns.Structural.Facade;
using DesignPatterns.Structural.Proxy;

namespace DesignPatterns.Tests.Structural;

public class AdapterTests
{
    private readonly IPaymentGateway _gateway = new LegacyBankAdapter(new LegacyBankClient());

    [Fact]
    public void Translates_decimal_amounts_to_the_legacy_xml_api()
    {
        var result = _gateway.Charge("4111111111111111", 149.90m, "TRY");

        Assert.True(result.Success);
        Assert.Equal("BNK-14990-1111", result.TransactionId);
    }

    [Fact]
    public void Maps_legacy_error_codes_to_a_result()
    {
        var result = _gateway.Charge("4111111111111111", 0m, "TRY");

        Assert.False(result.Success);
        Assert.Equal("Invalid amount", result.Error);
    }
}

public class DecoratorTests
{
    [Fact]
    public void Decorators_stack_and_add_behaviour()
    {
        var sql = new SqlProductRepository();
        var log = new List<string>();
        IProductRepository repository = new LoggingProductRepository(new CachingProductRepository(sql), log);

        repository.GetById(1);
        repository.GetById(1);
        repository.GetById(2);

        Assert.Equal(2, sql.DatabaseCalls); // second call for id 1 came from the cache
        Assert.Equal(6, log.Count);
    }
}

public class FacadeTests
{
    private readonly InventoryService _inventory = new();
    private readonly NotificationService _notifications = new();
    private CheckoutFacade Facade() => new(_inventory, new PaymentService(), new ShippingService(), _notifications);

    [Fact]
    public void Places_an_order_with_a_single_call()
    {
        var result = Facade().PlaceOrder("C1", "KEYBOARD", 2, 500m);

        Assert.True(result.Success);
        Assert.Equal("SHP-C1-KEYBOARD", result.TrackingNumber);
        Assert.Equal(3, _inventory.StockOf("KEYBOARD"));
        Assert.Single(_notifications.Sent);
    }

    [Fact]
    public void Releases_stock_when_payment_fails()
    {
        var result = Facade().PlaceOrder("C1", "KEYBOARD", 5, 5_000m);

        Assert.False(result.Success);
        Assert.Equal(5, _inventory.StockOf("KEYBOARD"));
    }

    [Fact]
    public void Rejects_out_of_stock_items()
        => Assert.Equal("Out of stock", Facade().PlaceOrder("C1", "MOUSE", 1, 100m).Message);
}

public class ProxyTests
{
    [Fact]
    public void Blocks_confidential_documents_for_non_admins_without_creating_the_real_service()
    {
        var created = 0;
        var proxy = new SecureDocumentProxy(new User("Ali", new HashSet<string> { "User" }), () =>
        {
            created++;
            return new DocumentStorage();
        });

        Assert.Throws<UnauthorizedAccessException>(() => proxy.Read("confidential/salaries.xlsx"));
        Assert.Equal(0, created);

        Assert.Equal("Contents of public/handbook.pdf", proxy.Read("public/handbook.pdf"));
        proxy.Read("public/other.pdf");
        Assert.Equal(1, created); // created lazily, once
    }

    [Fact]
    public void Admins_can_read_confidential_documents()
    {
        var proxy = new SecureDocumentProxy(new User("Ayşe", new HashSet<string> { "Admin" }), () => new DocumentStorage());
        Assert.Equal("Contents of confidential/salaries.xlsx", proxy.Read("confidential/salaries.xlsx"));
    }
}

public class CompositeTests
{
    [Fact]
    public void Bundles_and_products_are_priced_the_same_way()
    {
        var peripherals = new Bundle("Peripherals", discountRate: 0.10m)
            .Add(new SingleProduct("Keyboard", 1_000m))
            .Add(new SingleProduct("Mouse", 500m));

        var setup = new Bundle("Office setup")
            .Add(new SingleProduct("Monitor", 5_000m))
            .Add(peripherals);

        Assert.Equal(1_350m, peripherals.Price);
        Assert.Equal(6_350m, setup.Price);
        Assert.Equal(3, setup.ItemCount);
    }
}
