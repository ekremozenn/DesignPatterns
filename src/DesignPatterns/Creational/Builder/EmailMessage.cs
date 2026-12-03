namespace DesignPatterns.Creational.Builder;

/// <summary>Immutable product. It can only be created through <see cref="EmailMessageBuilder"/>.</summary>
public sealed class EmailMessage
{
    internal EmailMessage(string from, IReadOnlyList<string> to, IReadOnlyList<string> cc, string subject,
        string body, bool isHtml, IReadOnlyList<string> attachments)
    {
        From = from;
        To = to;
        Cc = cc;
        Subject = subject;
        Body = body;
        IsHtml = isHtml;
        Attachments = attachments;
    }

    public string From { get; }
    public IReadOnlyList<string> To { get; }
    public IReadOnlyList<string> Cc { get; }
    public string Subject { get; }
    public string Body { get; }
    public bool IsHtml { get; }
    public IReadOnlyList<string> Attachments { get; }
}

/// <summary>
/// Fluent builder: builds a complex object step by step and validates it once, in <see cref="Build"/>.
/// </summary>
public sealed class EmailMessageBuilder
{
    private string? _from;
    private readonly List<string> _to = [];
    private readonly List<string> _cc = [];
    private string _subject = string.Empty;
    private string _body = string.Empty;
    private bool _isHtml;
    private readonly List<string> _attachments = [];

    public EmailMessageBuilder From(string address) { _from = address; return this; }
    public EmailMessageBuilder To(params string[] addresses) { _to.AddRange(addresses); return this; }
    public EmailMessageBuilder Cc(params string[] addresses) { _cc.AddRange(addresses); return this; }
    public EmailMessageBuilder Subject(string subject) { _subject = subject; return this; }
    public EmailMessageBuilder TextBody(string body) { _body = body; _isHtml = false; return this; }
    public EmailMessageBuilder HtmlBody(string html) { _body = html; _isHtml = true; return this; }
    public EmailMessageBuilder Attach(string fileName) { _attachments.Add(fileName); return this; }

    public EmailMessage Build()
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(_from)) errors.Add("Sender is required.");
        if (_to.Count == 0) errors.Add("At least one recipient is required.");
        if (string.IsNullOrWhiteSpace(_subject)) errors.Add("Subject is required.");
        if (_attachments.Count > 10) errors.Add("At most 10 attachments are allowed.");
        if (errors.Count > 0)
            throw new InvalidOperationException(string.Join(" ", errors));

        return new EmailMessage(_from!, [.. _to], [.. _cc], _subject, _body, _isHtml, [.. _attachments]);
    }
}
