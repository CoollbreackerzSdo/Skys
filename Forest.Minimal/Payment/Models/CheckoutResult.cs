namespace Forest.Minimal.Payment.Models;

public sealed record CheckoutResult(Guid PurchaseId, string Url);
