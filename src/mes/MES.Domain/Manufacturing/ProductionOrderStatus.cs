namespace MES.Domain.Manufacturing;

/// <summary>Minimal lifecycle states for the synthetic job-shop research model.</summary>
public enum ProductionOrderStatus
{
    Draft = 0,
    Released = 1,
    InProgress = 2,
    Completed = 3,
    Cancelled = 4
}
