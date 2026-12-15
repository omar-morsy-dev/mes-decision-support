using MES.Domain.Manufacturing;

namespace MES.Domain.Tests.Manufacturing;

public sealed class ExternalReferenceTests
{
    [Fact]
    public void SameTuple_IsEqual()
    {
        var a = new ExternalReference("Synthetic", "Factory-A", "00042");
        var b = new ExternalReference("Synthetic", "Factory-A", "00042");
        Assert.Equal(a, b);
    }

    [Theory]
    [InlineData("Synthetic", "Factory-A", "00042", "Other", "Factory-A", "00042")]
    [InlineData("Synthetic", "Factory-A", "00042", "Synthetic", "Factory-B", "00042")]
    [InlineData("Synthetic", "Factory-A", "00042", "Synthetic", "Factory-A", "42")]
    public void ChangedComponent_IsNotEqual(string s1, string c1, string v1, string s2, string c2, string v2)
    {
        Assert.NotEqual(new ExternalReference(s1, c1, v1), new ExternalReference(s2, c2, v2));
    }

    [Theory]
    [InlineData(null, "Scope", "Value")]
    [InlineData(" ", "Scope", "Value")]
    [InlineData("Source", "", "Value")]
    [InlineData("Source", "Scope", "\t")]
    public void BlankComponent_IsRejected(string? source, string? scope, string? value)
    {
        Assert.Throws<DomainValidationException>(() => new ExternalReference(source!, scope!, value!));
    }

    [Fact]
    public void Values_ArePreservedWithoutImplicitNormalization()
    {
        var reference = new ExternalReference("Source", "Scope", "00042");
        Assert.Equal("00042", reference.Value);
    }
}
