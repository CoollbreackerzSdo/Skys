namespace Forest.Minimal.Payment.Models;

public sealed record PurchaseResult(
    Guid Id,
    string Status,
    decimal TotalPrice,
    string Currency,
    string? Email,
    DateTimeOffset Register,
    DateTimeOffset? PaidAt,
    IReadOnlyList<Guid> Products);
