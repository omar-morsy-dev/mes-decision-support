namespace MES.Domain.Manufacturing;

/// <summary>
/// Aggregate root representing one unit of manufacturing demand.
/// </summary>
/// <remarks>
/// Its operations will be added under Issue #17. This increment intentionally
/// has no persistence, machine assignment, or execution reporting behavior.
/// </remarks>
public sealed class ProductionOrder
{
    public Guid Id { get; }
    public ExternalReference ExternalReference { get; }
    public string MaterialReference { get; }

    /// <summary>Planned amount expressed in <see cref="UnitOfMeasure"/>.</summary>
    public decimal PlannedQuantity { get; }

    /// <summary>Explicit unit code; the supported vocabulary is defined later.</summary>
    public string UnitOfMeasure { get; }

    public ProductionOrderStatus Status { get; private set; }

    /// <summary>
    /// Creates an order in Draft with a caller-supplied, stable identity.
    /// </summary>
    public ProductionOrder(
        Guid id,
        ExternalReference externalReference,
        string materialReference,
        decimal plannedQuantity,
        string unitOfMeasure)
    {
        if (id == Guid.Empty)
        {
            throw new DomainValidationException(nameof(id), "Order identity cannot be empty.");
        }

        if (externalReference is null)
        {
            throw new DomainValidationException(nameof(externalReference), "External reference is required.");
        }

        if (string.IsNullOrWhiteSpace(materialReference))
        {
            throw new DomainValidationException(nameof(materialReference), "Material reference is required.");
        }

        if (plannedQuantity <= 0)
        {
            throw new DomainValidationException(nameof(plannedQuantity), "Planned quantity must be positive.");
        }

        if (string.IsNullOrWhiteSpace(unitOfMeasure))
        {
            throw new DomainValidationException(nameof(unitOfMeasure), "Unit of measure is required.");
        }

        Id = id;
        ExternalReference = externalReference;
        MaterialReference = materialReference;
        PlannedQuantity = plannedQuantity;
        UnitOfMeasure = unitOfMeasure;
        Status = ProductionOrderStatus.Draft;
    }

    /// <summary>Moves Draft to Released.</summary>
    public void Release() => Transition(ProductionOrderStatus.Draft, ProductionOrderStatus.Released);

    /// <summary>Moves Released to InProgress.</summary>
    public void Start() => Transition(ProductionOrderStatus.Released, ProductionOrderStatus.InProgress);

    /// <summary>Moves InProgress to Completed.</summary>
    public void Complete() => Transition(ProductionOrderStatus.InProgress, ProductionOrderStatus.Completed);

    /// <summary>
    /// Cancels an order before execution starts. An InProgress order requires
    /// a separate, explicitly modeled execution-adjustment policy.
    /// </summary>
    public void Cancel()
    {
        if (Status is not (ProductionOrderStatus.Draft or ProductionOrderStatus.Released))
        {
            throw new DomainStateException($"Cannot cancel a production order in state {Status}.");
        }

        Status = ProductionOrderStatus.Cancelled;
    }

    private void Transition(ProductionOrderStatus required, ProductionOrderStatus next)
    {
        if (Status != required)
        {
            // Make failed transitions atomic: never alter the state on failure.
            throw new DomainStateException($"Cannot move production order from {Status} to {next}; expected {required}.");
        }

        Status = next;
    }
}
