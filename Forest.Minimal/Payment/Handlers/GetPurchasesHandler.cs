using System.Collections.Immutable;
using Forest.Minimal.Payment.Models;

namespace Forest.Minimal.Payment.Handlers;

public sealed class GetPurchasesHandler(ForestContext context) : IHandler<EntityId, ImmutableArray<PurchaseResult>>
{
    public async Task<Result<ImmutableArray<PurchaseResult>>> HandlerAsync(EntityId request, CancellationToken token)
    {
        var purchases = await context.Purchases
            .Where(x => x.UserId == request)
            .Include(static x => x.Products)
            .OrderByDescending(static x => x.Register)
            .ToArrayAsync(token);

        return purchases
            .Select(static x => new PurchaseResult(
                x.Key.Value,
                x.Status.ToString(),
                x.TotalPrice,
                x.Currency,
                x.Email,
                x.Register,
                x.PaidAt,
                x.Products.Select(static p => p.ProductId.Value).ToImmutableArray()))
            .ToImmutableArray();
    }
}
