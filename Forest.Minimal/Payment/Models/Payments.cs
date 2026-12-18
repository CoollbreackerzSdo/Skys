namespace Forest.Minimal.Payment.Models;

//factura
public sealed class Payments : EntityBase
{
    public required EntityId UserId { get; set; }
    public required EntityId ProductId { get; init; }
    public required decimal Price { get; set; }
    public required EntityId PurchaseId { get; set; }
    public string? ProviderPaymentId { get; set; }
}
