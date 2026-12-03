namespace DesignPatterns.Creational.Prototype;

public sealed class Section
{
    public required string Title { get; set; }
    public required string Content { get; set; }
}

/// <summary>
/// Prototype: new documents are created by cloning a pre-configured template instead of
/// building them from scratch. <see cref="DeepClone"/> copies nested objects too, so edits
/// to a clone never leak back into the template.
/// </summary>
public sealed class DocumentTemplate
{
    public required string Name { get; set; }
    public List<Section> Sections { get; init; } = [];
    public Dictionary<string, string> Metadata { get; init; } = [];

    /// <summary>Shallow copy: the lists are shared with the original (usually a bug).</summary>
    public DocumentTemplate ShallowClone() => (DocumentTemplate)MemberwiseClone();

    /// <summary>Deep copy: every nested object is copied.</summary>
    public DocumentTemplate DeepClone() => new()
    {
        Name = Name,
        Sections = Sections.Select(s => new Section { Title = s.Title, Content = s.Content }).ToList(),
        Metadata = new Dictionary<string, string>(Metadata),
    };
}

/// <summary>A registry of ready-made prototypes.</summary>
public sealed class TemplateRegistry
{
    private readonly Dictionary<string, DocumentTemplate> _prototypes = new(StringComparer.OrdinalIgnoreCase);

    public void Register(DocumentTemplate prototype) => _prototypes[prototype.Name] = prototype;

    public DocumentTemplate Create(string name)
        => _prototypes.TryGetValue(name, out var prototype)
            ? prototype.DeepClone()
            : throw new KeyNotFoundException($"No template named '{name}'.");
}
