namespace MES.Domain.Manufacturing;

/// <summary>
/// Identifies a record within a declared external source and namespace.
/// </summary>
/// <remarks>
/// Values are deliberately preserved without normalization. Any source-specific
/// normalization must be defined before importing data (ADR-0001).
/// </remarks>
public sealed record ExternalReference
{
    public string Source { get; }
    public string Scope { get; }
    public string Value { get; }

    public ExternalReference(string source, string scope, string value)
    {
        Source = RequireValue(source, nameof(source));
        Scope = RequireValue(scope, nameof(scope));
        Value = RequireValue(value, nameof(value));
    }

    private static string RequireValue(string? value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException(name, $"{name} is required.");
        }

        // Preserve leading zeros, case and whitespace until a source-specific
        // normalization policy is explicitly approved.
        return value;
    }
}
