using DesignPatterns.Creational.AbstractFactory;
using DesignPatterns.Creational.Builder;
using DesignPatterns.Creational.FactoryMethod;
using DesignPatterns.Creational.Prototype;
using DesignPatterns.Creational.Singleton;

namespace DesignPatterns.Tests.Creational;

public class SingletonTests
{
    [Fact]
    public async Task Only_one_instance_is_created_even_from_many_threads()
    {
        var instances = await Task.WhenAll(Enumerable.Range(0, 100).Select(_ => Task.Run(() => AppSettings.Instance)));

        Assert.All(instances, i => Assert.Same(AppSettings.Instance, i));
        Assert.Equal(1, AppSettings.CreatedCount);
    }
}

public class FactoryMethodTests
{
    [Fact]
    public void Each_creator_produces_its_own_notification()
    {
        Assert.StartsWith("[EMAIL", new EmailSender().Notify("ali@example.com", "Hi"));
        Assert.StartsWith("[SMS", new SmsSender().Notify("05321234567", "Hi"));
        Assert.StartsWith("[PUSH", new PushSender().Notify("device-1", "Hi"));
    }

    [Fact]
    public void Sms_truncates_long_messages()
    {
        var result = new SmsSender().Notify("05321234567", new string('x', 200));
        Assert.EndsWith("...", result);
    }

    [Fact]
    public void Simple_factory_rejects_unknown_channels()
        => Assert.Throws<NotSupportedException>(() => NotificationFactory.Create("fax"));
}

public class AbstractFactoryTests
{
    [Fact]
    public void SqlServer_family_produces_matching_syntax()
        => Assert.Equal(
            "SELECT * FROM [Orders] ORDER BY [CreatedAt] OFFSET 20 ROWS FETCH NEXT 10 ROWS ONLY",
            new QueryWriter(new SqlServerDialectFactory()).SelectPage("Orders", "CreatedAt", page: 3, pageSize: 10));

    [Fact]
    public void PostgreSql_family_produces_matching_syntax()
        => Assert.Equal(
            "SELECT * FROM \"Orders\" ORDER BY \"CreatedAt\" LIMIT 10 OFFSET 20",
            new QueryWriter(new PostgreSqlDialectFactory()).SelectPage("Orders", "CreatedAt", page: 3, pageSize: 10));

    [Fact]
    public void Quoters_escape_closing_characters()
    {
        Assert.Equal("[a]]b]", new SqlServerDialectFactory().CreateQuoter().Quote("a]b"));
        Assert.Equal("\"a\"\"b\"", new PostgreSqlDialectFactory().CreateQuoter().Quote("a\"b"));
    }
}

public class BuilderTests
{
    [Fact]
    public void Builds_a_complete_message_fluently()
    {
        var email = new EmailMessageBuilder()
            .From("noreply@shop.com")
            .To("ayse@example.com", "mehmet@example.com")
            .Cc("audit@shop.com")
            .Subject("Siparişiniz alındı")
            .HtmlBody("<h1>Teşekkürler</h1>")
            .Attach("invoice.pdf")
            .Build();

        Assert.Equal(2, email.To.Count);
        Assert.True(email.IsHtml);
        Assert.Single(email.Attachments);
    }

    [Fact]
    public void Missing_required_parts_are_reported_together()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => new EmailMessageBuilder().Build());
        Assert.Contains("Sender", ex.Message);
        Assert.Contains("recipient", ex.Message);
        Assert.Contains("Subject", ex.Message);
    }
}

public class PrototypeTests
{
    private static DocumentTemplate Contract() => new()
    {
        Name = "Contract",
        Sections = [new() { Title = "Parties", Content = "{A} and {B}" }],
        Metadata = { ["version"] = "1" },
    };

    [Fact]
    public void Deep_clone_is_independent_from_the_prototype()
    {
        var registry = new TemplateRegistry();
        var prototype = Contract();
        registry.Register(prototype);

        var copy = registry.Create("contract");
        copy.Sections[0].Content = "Ayşe and Mehmet";
        copy.Metadata["version"] = "2";

        Assert.Equal("{A} and {B}", prototype.Sections[0].Content);
        Assert.Equal("1", prototype.Metadata["version"]);
    }

    [Fact]
    public void Shallow_clone_shares_nested_objects()
    {
        var prototype = Contract();
        var copy = prototype.ShallowClone();
        copy.Sections[0].Content = "changed";

        Assert.Equal("changed", prototype.Sections[0].Content); // the classic shallow-copy pitfall
    }
}
