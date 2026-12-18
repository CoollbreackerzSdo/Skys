namespace Forest.Minimal.Payment.Services;

public sealed class PaymentOptions
{
    public required string SuccessUrl { get; init; }
    public required string CancelUrl { get; init; }
    public string Currency { get; init; } = "usd";
}
