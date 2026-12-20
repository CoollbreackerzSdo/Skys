using System.Text.Json;
using Forest.Minimal.Payment.Services.Provider;
using Stripe;
using Stripe.Checkout;

namespace Forest.Minimal.Payment.Services.Stripe;

public sealed class StripeProvider : IProvider
{
    private readonly StripeOptions _options;
    private readonly Lazy<StripeClient> _client;

    public StripeProvider(StripeOptions options)
    {
        _options = options;
        _client = new(() => new StripeClient(apiKey: options.SecretKey));
    }

    public string Name => "stripe";

    private StripeClient Client => _client.Value;

    public async Task<ProviderProduct> CreateProductAsync(ProviderProductRequest request, CancellationToken token)
    {
        try
        {
            var product = await Client.V1.Products.CreateAsync(new ProductCreateOptions
            {
                Name = request.Name,
                Description = request.Description
            }, cancellationToken: token);

            var price = await Client.V1.Prices.CreateAsync(new PriceCreateOptions
            {
                Product = product.Id,
                Currency = request.Currency,
                UnitAmount = ToMinorUnits(request.Price)
            }, cancellationToken: token);

            return new ProviderProduct(product.Id, price.Id);
        }
        catch (StripeException exception)
        {
            throw new ProviderException(exception.Message, exception);
        }
    }

    public async Task<ProviderCheckout> CreateCheckoutAsync(ProviderCheckoutRequest request, CancellationToken token)
    {
        var metadata = request.Metadata is null
            ? new Dictionary<string, string>()
            : new Dictionary<string, string>(request.Metadata);

        metadata["purchase_id"] = request.PurchaseId.Value.ToString();

        var options = new SessionCreateOptions
        {
            Mode = "payment",
            SuccessUrl = request.SuccessUrl,
            CancelUrl = request.CancelUrl,
            ClientReferenceId = request.PurchaseId.Value.ToString(),
            CustomerEmail = request.Email,
            CustomerCreation = "always",
            Metadata = metadata,
            LineItems = request.Lines.Select(static line => new SessionLineItemOptions
            {
                Price = line.PriceId,
                Quantity = line.Quantity
            }).ToList()
        };

        try
        {
            var session = await Client.V1.Checkout.Sessions.CreateAsync(
                options,
                new RequestOptions { IdempotencyKey = request.IdempotencyKey },
                token);

            if (string.IsNullOrWhiteSpace(session.Url))
                throw new ProviderException("El proveedor de pagos no devolvió la URL de la sesión.");

            return new ProviderCheckout(session.Id, session.Url);
        }
        catch (StripeException exception)
        {
            throw new ProviderException(exception.Message, exception);
        }
    }

    public ProviderEvent ParseEvent(string payload, string signature)
    {
        try
        {
            var stripeEvent = EventUtility.ConstructEvent(
                payload,
                signature,
                _options.WebhookSecret,
                throwOnApiVersionMismatch: false);

            return stripeEvent.Data.Object switch
            {
                Session session => ParseSessionEvent(stripeEvent, session),
                Charge charge when stripeEvent.Type == "charge.refunded" => ParseRefundEvent(stripeEvent, charge),
                _ => new ProviderEvent(
                    stripeEvent.Id,
                    stripeEvent.Type,
                    ProviderEventKind.Ignored,
                    null,
                    null,
                    null,
                    null,
                    null,
                    0m,
                    string.Empty)
            };
        }
        catch (StripeException exception)
        {
            throw new ProviderException(exception.Message, exception);
        }
        catch (JsonException exception)
        {
            throw new ProviderException(exception.Message, exception);
        }
    }

    public async Task<ProviderRefund> RefundAsync(ProviderRefundRequest request, CancellationToken token)
    {
        try
        {
            var refund = await Client.V1.Refunds.CreateAsync(new RefundCreateOptions
            {
                PaymentIntent = request.PaymentId,
                Amount = request.Amount.HasValue ? ToMinorUnits(request.Amount.Value) : null
            }, cancellationToken: token);

            return new ProviderRefund(refund.Id, refund.Status ?? "unknown");
        }
        catch (StripeException exception)
        {
            throw new ProviderException(exception.Message, exception);
        }
    }

    private static ProviderEvent ParseSessionEvent(Event stripeEvent, Session session)
    {
        var reference = session.Metadata?.GetValueOrDefault("purchase_id") ?? session.ClientReferenceId;

        var kind = stripeEvent.Type switch
        {
            "checkout.session.completed" when session.PaymentStatus == "paid" => ProviderEventKind.CheckoutPaid,
            "checkout.session.async_payment_succeeded" => ProviderEventKind.CheckoutPaid,
            "checkout.session.async_payment_failed" => ProviderEventKind.CheckoutFailed,
            "checkout.session.expired" => ProviderEventKind.CheckoutExpired,
            _ => ProviderEventKind.Ignored
        };

        return new ProviderEvent(
            stripeEvent.Id,
            stripeEvent.Type,
            kind,
            reference,
            session.Id,
            session.PaymentIntentId,
            session.CustomerId,
            session.CustomerDetails?.Email ?? session.CustomerEmail,
            FromMinorUnits(session.AmountTotal),
            session.Currency ?? string.Empty);
    }

    private static ProviderEvent ParseRefundEvent(Event stripeEvent, Charge charge)
        => new(
            stripeEvent.Id,
            stripeEvent.Type,
            ProviderEventKind.Refunded,
            null,
            null,
            charge.PaymentIntentId,
            charge.CustomerId,
            charge.BillingDetails?.Email,
            FromMinorUnits(charge.AmountRefunded),
            charge.Currency ?? string.Empty);

    private static long ToMinorUnits(decimal amount)
        => checked((long)decimal.Round(amount * 100m, 0, MidpointRounding.AwayFromZero));

    private static decimal FromMinorUnits(long? amount)
        => (amount ?? 0L) / 100m;
}
