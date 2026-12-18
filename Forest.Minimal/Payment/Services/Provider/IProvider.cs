namespace Forest.Minimal.Payment.Services.Provider;

public interface IProvider
{
    string Name { get; }

    Task<ProviderProduct> CreateProductAsync(ProviderProductRequest request, CancellationToken token);

    Task<ProviderCheckout> CreateCheckoutAsync(ProviderCheckoutRequest request, CancellationToken token);

    ProviderEvent ParseEvent(string payload, string signature);

    Task<ProviderRefund> RefundAsync(ProviderRefundRequest request, CancellationToken token);
}

public sealed record ProviderProductRequest(string Name, string Description, decimal Price, string Currency);

public sealed record ProviderProduct(string ProductId, string PriceId);

public sealed record ProviderCheckoutLine(string PriceId, long Quantity = 1);

public sealed record ProviderCheckoutRequest(
    EntityId PurchaseId,
    string Email,
    IReadOnlyList<ProviderCheckoutLine> Lines,
    string SuccessUrl,
    string CancelUrl,
    string IdempotencyKey,
    IReadOnlyDictionary<string, string>? Metadata = null);

public sealed record ProviderCheckout(string SessionId, string Url);

public sealed record ProviderRefundRequest(string PaymentId, decimal? Amount = null);

public sealed record ProviderRefund(string RefundId, string Status);

public enum ProviderEventKind
{
    Ignored,
    CheckoutPaid,
    CheckoutFailed,
    CheckoutExpired,
    Refunded
}

public sealed record ProviderEvent(
    string Id,
    string Type,
    ProviderEventKind Kind,
    string? Reference,
    string? SessionId,
    string? PaymentId,
    string? CustomerId,
    string? Email,
    decimal Amount,
    string Currency);

public sealed class ProviderException(string message, Exception? innerException = null) : Exception(message, innerException);
