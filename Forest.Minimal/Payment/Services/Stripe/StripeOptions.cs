namespace Forest.Minimal.Payment.Services.Stripe;

public sealed class StripeOptions
{
    public required string SecretKey { get; init; }
    public required string WebhookSecret { get; init; }
}
