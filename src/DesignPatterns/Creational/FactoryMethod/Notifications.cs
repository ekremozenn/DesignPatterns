namespace DesignPatterns.Creational.FactoryMethod;

public interface INotification
{
    string Channel { get; }
    string Send(string recipient, string message);
}

public sealed class EmailNotification : INotification
{
    public string Channel => "email";
    public string Send(string recipient, string message) => $"[EMAIL to {recipient}] {message}";
}

public sealed class SmsNotification : INotification
{
    public string Channel => "sms";

    // SMS has a length limit: the product decides, the caller does not need to know.
    public string Send(string recipient, string message)
        => $"[SMS to {recipient}] {(message.Length > 160 ? message[..157] + "..." : message)}";
}

public sealed class PushNotification : INotification
{
    public string Channel => "push";
    public string Send(string recipient, string message) => $"[PUSH to device {recipient}] {message}";
}

/// <summary>
/// Creator. Subclasses decide which <see cref="INotification"/> to create (the factory method);
/// the shared workflow in <see cref="Notify"/> stays the same.
/// </summary>
public abstract class NotificationSender
{
    protected abstract INotification CreateNotification();

    public string Notify(string recipient, string message)
    {
        if (string.IsNullOrWhiteSpace(recipient))
            throw new ArgumentException("Recipient is required.", nameof(recipient));

        var notification = CreateNotification();
        return notification.Send(recipient, message);
    }
}

public sealed class EmailSender : NotificationSender
{
    protected override INotification CreateNotification() => new EmailNotification();
}

public sealed class SmsSender : NotificationSender
{
    protected override INotification CreateNotification() => new SmsNotification();
}

public sealed class PushSender : NotificationSender
{
    protected override INotification CreateNotification() => new PushNotification();
}

/// <summary>The "simple factory" variant most .NET code uses: pick the product from a key.</summary>
public static class NotificationFactory
{
    public static INotification Create(string channel) => channel.ToLowerInvariant() switch
    {
        "email" => new EmailNotification(),
        "sms" => new SmsNotification(),
        "push" => new PushNotification(),
        _ => throw new NotSupportedException($"Unknown channel '{channel}'."),
    };
}
