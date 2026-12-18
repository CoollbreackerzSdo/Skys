using System.Collections.Immutable;
using Forest.Minimal.Payment.Models;
using Forest.Minimal.Payment.Services.Provider;

namespace Forest.Minimal.Payment.Handlers;

public sealed class PaymentWebhookHandler(ForestContext context, IProvider provider, ILogger<PaymentWebhookHandler> logger) : IHandler<PaymentWebhookRequest, bool>
{
    public async Task<Result<bool>> HandlerAsync(PaymentWebhookRequest request, CancellationToken token)
    {
        ProviderEvent providerEvent;
        try
        {
            providerEvent = provider.ParseEvent(request.Payload, request.Signature);
        }
        catch (ProviderException)
        {
            return Result.Error("La firma del webhook no es válida.");
        }

        if (providerEvent.Kind == ProviderEventKind.Ignored) return Result.Success(true);

        if (await context.PaymentEvents.AnyAsync(x => x.EventId == providerEvent.Id, token))
            return Result.Success(true);

        switch (providerEvent.Kind)
        {
            case ProviderEventKind.CheckoutPaid:
                await MarkPaidAsync(providerEvent, token);
                break;
            case ProviderEventKind.CheckoutFailed:
                await ChangePendingStatusAsync(providerEvent, PurchaseStatus.Failed, token);
                break;
            case ProviderEventKind.CheckoutExpired:
                await ChangePendingStatusAsync(providerEvent, PurchaseStatus.Canceled, token);
                break;
            case ProviderEventKind.Refunded:
                await MarkRefundedAsync(providerEvent, token);
                break;
        }

        context.PaymentEvents.Add(new PaymentEvent
        {
            EventId = providerEvent.Id,
            Type = providerEvent.Type
        });

        await context.SaveChangesAsync(token);

        return Result.Success(true);
    }

    private Task<Purchase?> FindPurchaseAsync(ProviderEvent providerEvent, CancellationToken token)
    {
        if (!string.IsNullOrWhiteSpace(providerEvent.SessionId))
        {
            var sessionId = providerEvent.SessionId;
            return context.Purchases
                .Include(static x => x.Products)
                .FirstOrDefaultAsync(x => x.ProviderSessionId == sessionId, token);
        }

        if (Guid.TryParse(providerEvent.Reference, out var purchaseId))
        {
            EntityId key = purchaseId;
            return context.Purchases
                .Include(static x => x.Products)
                .FirstOrDefaultAsync(x => x.Key == key, token);
        }

        if (!string.IsNullOrWhiteSpace(providerEvent.PaymentId))
        {
            var paymentId = providerEvent.PaymentId;
            return context.Purchases
                .Include(static x => x.Products)
                .FirstOrDefaultAsync(x => x.ProviderPaymentId == paymentId, token);
        }

        return Task.FromResult<Purchase?>(null);
    }

    private async Task MarkPaidAsync(ProviderEvent providerEvent, CancellationToken token)
    {
        var purchase = await FindPurchaseAsync(providerEvent, token);
        if (purchase is null)
        {
            logger.LogWarning("No se encontró la compra para el evento {EventId}.", providerEvent.Id);
            return;
        }

        if (purchase.Status == PurchaseStatus.Paid) return;

        var expectedAmount = decimal.Round(purchase.TotalPrice, 2, MidpointRounding.AwayFromZero);
        var receivedAmount = decimal.Round(providerEvent.Amount, 2, MidpointRounding.AwayFromZero);
        var sameCurrency = string.IsNullOrWhiteSpace(providerEvent.Currency)
            || string.Equals(providerEvent.Currency, purchase.Currency, StringComparison.OrdinalIgnoreCase);

        if (expectedAmount != receivedAmount || !sameCurrency)
        {
            logger.LogWarning(
                "El pago {PaymentId} no coincide con la compra {PurchaseId}. Esperado {Expected} {Currency}, recibido {Received} {ReceivedCurrency}.",
                providerEvent.PaymentId,
                purchase.Key.Value,
                expectedAmount,
                purchase.Currency,
                receivedAmount,
                providerEvent.Currency);
            return;
        }

        purchase.Status = PurchaseStatus.Paid;
        purchase.ProviderPaymentId = providerEvent.PaymentId ?? purchase.ProviderPaymentId;
        purchase.ProviderCustomerId = providerEvent.CustomerId ?? purchase.ProviderCustomerId;
        if (!string.IsNullOrWhiteSpace(providerEvent.Email)) purchase.Email = providerEvent.Email;
        purchase.PaidAt = DateTimeOffset.UtcNow;

        var productIds = purchase.Products.Select(static x => x.ProductId).ToImmutableArray();
        var prices = await context.Products
            .Where(x => productIds.Contains(x.Key))
            .Select(static x => new { x.Key, x.Price })
            .ToDictionaryAsync(static x => x.Key, static x => x.Price, token);

        foreach (var item in purchase.Products)
        {
            context.Payments.Add(new Payments
            {
                UserId = purchase.UserId,
                ProductId = item.ProductId,
                PurchaseId = purchase.Key,
                Price = prices.GetValueOrDefault(item.ProductId),
                ProviderPaymentId = providerEvent.PaymentId
            });
        }
    }

    private async Task ChangePendingStatusAsync(ProviderEvent providerEvent, PurchaseStatus status, CancellationToken token)
    {
        var purchase = await FindPurchaseAsync(providerEvent, token);
        if (purchase is null) return;
        if (purchase.Status != PurchaseStatus.Pending) return;

        purchase.Status = status;
    }

    private async Task MarkRefundedAsync(ProviderEvent providerEvent, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(providerEvent.PaymentId)) return;

        var paymentId = providerEvent.PaymentId;
        var purchase = await context.Purchases.FirstOrDefaultAsync(x => x.ProviderPaymentId == paymentId, token);
        if (purchase is null)
        {
            logger.LogWarning("No se encontró la compra para el reembolso del pago {PaymentId}.", paymentId);
            return;
        }

        purchase.Status = PurchaseStatus.Refunded;
    }
}

public sealed record PaymentWebhookRequest(string Payload, string Signature);
