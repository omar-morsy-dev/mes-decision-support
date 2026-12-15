namespace MES.Domain.Manufacturing;

/// <summary>Signals an invalid lifecycle transition in a manufacturing entity.</summary>
public sealed class DomainStateException : InvalidOperationException
{
    public DomainStateException(string message) : base(message)
    {
    }
}
