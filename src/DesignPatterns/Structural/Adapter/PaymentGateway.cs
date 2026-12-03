using System.Globalization;
using System.Xml.Linq;

namespace DesignPatterns.Structural.Adapter;

/// <summary>The interface our application expects.</summary>
public interface IPaymentGateway
{
    PaymentResult Charge(string cardToken, decimal amount, string currency);
}

public sealed record PaymentResult(bool Success, string? TransactionId, string? Error);

/// <summary>
/// A third-party / legacy SDK we cannot change: XML in, XML out, amounts in kuruş (cents).
/// </summary>
public sealed class LegacyBankClient
{
    public string ProcessXml(string requestXml)
    {
        var request = XElement.Parse(requestXml);
        var amount = long.Parse(request.Element("AmountInCents")!.Value, CultureInfo.InvariantCulture);
        return amount <= 0
            ? "<Response><Code>51</Code><Message>Invalid amount</Message></Response>"
            : $"<Response><Code>00</Code><RefNo>BNK-{amount}-{request.Element("Card")!.Value[^4..]}</RefNo></Response>";
    }
}

/// <summary>
/// Adapter: implements <see cref="IPaymentGateway"/> by translating to and from the legacy XML API.
/// The rest of the application never sees XML or cents.
/// </summary>
public sealed class LegacyBankAdapter(LegacyBankClient client) : IPaymentGateway
{
    public PaymentResult Charge(string cardToken, decimal amount, string currency)
    {
        var request = new XElement("Request",
            new XElement("Card", cardToken),
            new XElement("AmountInCents", ((long)Math.Round(amount * 100, MidpointRounding.AwayFromZero)).ToString(CultureInfo.InvariantCulture)),
            new XElement("Currency", currency));

        var response = XElement.Parse(client.ProcessXml(request.ToString()));
        return response.Element("Code")!.Value == "00"
            ? new PaymentResult(true, response.Element("RefNo")!.Value, null)
            : new PaymentResult(false, null, response.Element("Message")?.Value ?? "Unknown error");
    }
}
