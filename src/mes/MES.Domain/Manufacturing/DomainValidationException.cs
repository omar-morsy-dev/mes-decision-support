namespace MES.Domain.Manufacturing;

/// <summary>Signals that an input violates a manufacturing domain invariant.</summary>
public sealed class DomainValidationException : ArgumentException
{
    public DomainValidationException(string parameterName, string message)
        : base(message, parameterName)
    {
    }
}
