namespace DesignPatterns.Structural.Proxy;

public interface IDocumentService
{
    string Read(string documentId);
}

/// <summary>Real subject: expensive to create (e.g. opens a connection to storage).</summary>
public sealed class DocumentStorage : IDocumentService
{
    public static int Instances;

    public DocumentStorage() => Interlocked.Increment(ref Instances);

    public string Read(string documentId) => $"Contents of {documentId}";
}

public sealed record User(string Name, IReadOnlySet<string> Roles);

/// <summary>
/// Proxy with the same interface as the real service. It adds:
/// - protection: only users with the right role can read confidential documents
/// - lazy creation: the expensive <see cref="DocumentStorage"/> is created on first real use
/// </summary>
public sealed class SecureDocumentProxy(User user, Func<IDocumentService> factory) : IDocumentService
{
    private readonly Lazy<IDocumentService> _real = new(factory);

    public string Read(string documentId)
    {
        if (documentId.StartsWith("confidential/", StringComparison.OrdinalIgnoreCase) && !user.Roles.Contains("Admin"))
            throw new UnauthorizedAccessException($"{user.Name} cannot read {documentId}.");

        return _real.Value.Read(documentId);
    }
}
