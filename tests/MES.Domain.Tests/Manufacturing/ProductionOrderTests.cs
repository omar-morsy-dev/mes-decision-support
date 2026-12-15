using MES.Domain.Manufacturing;

namespace MES.Domain.Tests.Manufacturing;

public sealed class ProductionOrderTests
{
    private static readonly Guid OrderId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

    private static ProductionOrder CreateOrder(
        Guid? id = null,
        ExternalReference? reference = null,
        string material = "MAT-01",
        decimal quantity = 10m,
        string unit = "pcs") =>
        new(id ?? OrderId, reference ?? new ExternalReference("Synthetic", "Factory-A", "ORD-01"),
            material, quantity, unit);

    [Fact]
    public void ValidOrder_StartsDraftWithStableIdentity()
    {
        var order = CreateOrder();
        Assert.Equal(OrderId, order.Id);
        Assert.Equal(ProductionOrderStatus.Draft, order.Status);
        Assert.Equal(10m, order.PlannedQuantity);
        Assert.Equal("pcs", order.UnitOfMeasure);
    }

    [Fact]
    public void EmptyIdentity_IsRejected() =>
        Assert.Throws<DomainValidationException>(() => CreateOrder(id: Guid.Empty));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void NonPositiveQuantity_IsRejected(decimal quantity) =>
        Assert.Throws<DomainValidationException>(() => CreateOrder(quantity: quantity));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void BlankMaterial_IsRejected(string material) =>
        Assert.Throws<DomainValidationException>(() => CreateOrder(material: material));

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void BlankUnit_IsRejected(string unit) =>
        Assert.Throws<DomainValidationException>(() => CreateOrder(unit: unit));

    [Fact]
    public void NullExternalReference_IsRejected() =>
        Assert.Throws<DomainValidationException>(() =>
            new ProductionOrder(OrderId, null!, "MAT-01", 1m, "pcs"));

    [Fact]
    public void Lifecycle_FollowsAllowedTransitions_WithoutChangingIdentity()
    {
        var order = CreateOrder();
        order.Release();
        Assert.Equal(ProductionOrderStatus.Released, order.Status);
        order.Start();
        Assert.Equal(ProductionOrderStatus.InProgress, order.Status);
        order.Complete();
        Assert.Equal(ProductionOrderStatus.Completed, order.Status);
        Assert.Equal(OrderId, order.Id);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Cancellation_IsAllowedOnlyBeforeExecution(bool releaseFirst)
    {
        var order = CreateOrder();
        if (releaseFirst) order.Release();
        order.Cancel();
        Assert.Equal(ProductionOrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void IllegalStart_DoesNotChangeState()
    {
        var order = CreateOrder();
        Assert.Throws<DomainStateException>(() => order.Start());
        Assert.Equal(ProductionOrderStatus.Draft, order.Status);
    }

    [Fact]
    public void IllegalCompletion_DoesNotChangeState()
    {
        var order = CreateOrder();
        order.Release();
        Assert.Throws<DomainStateException>(() => order.Complete());
        Assert.Equal(ProductionOrderStatus.Released, order.Status);
    }

    [Fact]
    public void InProgressCancellation_IsRejected()
    {
        var order = CreateOrder();
        order.Release();
        order.Start();
        Assert.Throws<DomainStateException>(() => order.Cancel());
        Assert.Equal(ProductionOrderStatus.InProgress, order.Status);
    }

    [Fact]
    public void TerminalState_CannotBeRestarted()
    {
        var order = CreateOrder();
        order.Cancel();
        Assert.Throws<DomainStateException>(() => order.Release());
        Assert.Equal(ProductionOrderStatus.Cancelled, order.Status);
    }
}
