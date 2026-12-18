using System.Collections.Immutable;
using Forest.Minimal.Payment.Models;

namespace Forest.Minimal.Payment.Handlers;

public sealed class GetProductsHandler(ForestContext context) : IHandler<QueryFilterRequest, ImmutableArray<ProductResult>>
{
    public async Task<Result<ImmutableArray<ProductResult>>> HandlerAsync(QueryFilterRequest request, CancellationToken token)
    {
        var query = from product in context.Products
                    join movie in context.Movies on product.ElementId equals movie.Key
                    select new { product, movie };

        var ordered = request.Order switch
        {
            Order.Asc => query.OrderBy(static x => x.product.Register),
            _ => query.OrderByDescending(static x => x.product.Register)
        };

        var result = await ordered
            .Skip(request.Skip)
            .Take(request.Take)
            .Select(static x => new ProductResult(
                x.product.Key.Value,
                x.product.ElementId.Value,
                x.movie.Name,
                x.movie.Detail.Description,
                x.product.Price,
                x.product.Currency,
                x.product.State.ToString()))
            .ToArrayAsync(token);

        return result.ToImmutableArray();
    }
}
