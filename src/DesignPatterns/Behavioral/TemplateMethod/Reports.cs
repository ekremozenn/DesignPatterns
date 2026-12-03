using System.Globalization;
using System.Text;

namespace DesignPatterns.Behavioral.TemplateMethod;

public sealed record SalesRow(string Product, int Quantity, decimal Revenue);

/// <summary>
/// Template method: <see cref="Export"/> fixes the algorithm's steps and their order;
/// subclasses fill in the format-specific steps. Hooks (<see cref="WriteFooter"/>) are optional.
/// </summary>
public abstract class ReportExporter
{
    protected static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    public string Export(string title, IReadOnlyList<SalesRow> rows)
    {
        var sb = new StringBuilder();
        WriteHeader(sb, title);
        foreach (var row in rows)
            WriteRow(sb, row);
        WriteFooter(sb, rows);
        return sb.ToString().TrimEnd();
    }

    protected abstract void WriteHeader(StringBuilder sb, string title);
    protected abstract void WriteRow(StringBuilder sb, SalesRow row);

    /// <summary>Hook: does nothing unless a subclass overrides it.</summary>
    protected virtual void WriteFooter(StringBuilder sb, IReadOnlyList<SalesRow> rows) { }
}

public sealed class CsvReportExporter : ReportExporter
{
    protected override void WriteHeader(StringBuilder sb, string title) => sb.AppendLine("Product,Quantity,Revenue");

    protected override void WriteRow(StringBuilder sb, SalesRow row)
        => sb.AppendLine(string.Create(Invariant, $"{Escape(row.Product)},{row.Quantity},{row.Revenue:0.00}"));

    private static string Escape(string value)
        => value.Contains(',') || value.Contains('"') ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
}

public sealed class MarkdownReportExporter : ReportExporter
{
    protected override void WriteHeader(StringBuilder sb, string title)
    {
        sb.AppendLine($"## {title}").AppendLine();
        sb.AppendLine("| Product | Quantity | Revenue |").AppendLine("| --- | ---: | ---: |");
    }

    protected override void WriteRow(StringBuilder sb, SalesRow row)
        => sb.AppendLine(string.Create(Invariant, $"| {row.Product} | {row.Quantity} | {row.Revenue:0.00} |"));

    protected override void WriteFooter(StringBuilder sb, IReadOnlyList<SalesRow> rows)
        => sb.AppendLine(string.Create(Invariant, $"| **Total** | **{rows.Sum(r => r.Quantity)}** | **{rows.Sum(r => r.Revenue):0.00}** |"));
}
