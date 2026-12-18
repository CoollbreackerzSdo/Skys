namespace Forest.Minimal.Payment.Models;

public sealed record ProductResult(Guid Id, Guid ElementId, string Name, string Description, decimal Price, string Currency, string State);
