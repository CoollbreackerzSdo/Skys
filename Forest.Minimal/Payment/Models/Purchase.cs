namespace Forest.Minimal.Payment.Models;

//el carrito del usuario
public sealed class Purchase : EntityBase
{
    public required EntityId UserId { get; init; }
    public required decimal TotalPrice { get; set; }
    public string Currency { get; init; } = "usd";
    public PurchaseStatus Status { get; set; } = PurchaseStatus.Pending;
    public string? Email { get; set; }
    public string? ProviderSessionId { get; set; }
    public string? ProviderPaymentId { get; set; }
    public string? ProviderCustomerId { get; set; }
    public DateTimeOffset? PaidAt { get; set; }
    public ICollection<ProductsPurchase> Products { get; set; } = new HashSet<ProductsPurchase>();
}
