using System.Collections.Immutable;
using Forest.Minimal.Account.Services.Session;
using Forest.Minimal.Payment.Models;
using Forest.Minimal.Payment.Services;
using Forest.Minimal.Payment.Services.Provider;

namespace Forest.Minimal.Payment.Handlers;

public sealed class CreateCheckoutHandler(ForestContext context, IProvider provider, PaymentOptions options, ICurrentUser currentUser) : IHandler<CreateCheckoutRequest, CheckoutResult>
{
    public async Task<Result<CheckoutResult>> HandlerAsync(CreateCheckoutRequest request, CancellationToken token)
    {
        if (currentUser.UserId is not { } userId) return Result.Unauthorized();

        var user = await context.Users
            .Where(x => x.Key == userId)
            .Select(static x => new { x.Key, x.Security.Email })
            .FirstOrDefaultAsync(token);
        if (user is null) return Result.Unauthorized();

        var productIds = request.Products
            .Distinct()
            .Select(static id => (EntityId)id)
            .ToImmutableArray();

        var products = await context.Products
            .Where(x => productIds.Contains(x.Key) && x.State == ProductState.Stock)
            .ToArrayAsync(token);

        if (products.Length != productIds.Length) return Result.NotFound();

        if (products.Any(static x => string.IsNullOrWhiteSpace(x.ProviderPriceId)))
            return Result.Error("Uno de los productos no está disponible para compra.");

        var purchase = new Purchase
        {
            UserId = user.Key,
            TotalPrice = products.Sum(static x => x.Price),
            Currency = options.Currency,
            Email = user.Email,
            Status = PurchaseStatus.Pending
        };

        foreach (var product in products)
            purchase.Products.Add(new ProductsPurchase(purchase.Key, product.Key));

        context.Purchases.Add(purchase);
        await context.SaveChangesAsync(token);

        ProviderCheckout checkout;
        try
        {
            checkout = await provider.CreateCheckoutAsync(new ProviderCheckoutRequest(
                purchase.Key,
                user.Email,
                products.Select(static x => new ProviderCheckoutLine(x.ProviderPriceId!, 1)).ToImmutableArray(),
                options.SuccessUrl,
                options.CancelUrl,
                $"checkout:{purchase.Key.Value}"), token);
        }
        catch (ProviderException)
        {
            purchase.Status = PurchaseStatus.Failed;
            await context.SaveChangesAsync(token);
            return Result.Error("No se pudo iniciar el pago.");
        }

        purchase.ProviderSessionId = checkout.SessionId;
        await context.SaveChangesAsync(token);

        return Result.Success(new CheckoutResult(purchase.Key.Value, checkout.Url));
    }
}

public sealed record CreateCheckoutRequest(IReadOnlyList<Guid> Products);
