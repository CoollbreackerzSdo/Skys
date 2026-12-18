using Forest.Minimal.Payment.Models;
using Forest.Minimal.Payment.Services;
using Forest.Minimal.Payment.Services.Provider;

namespace Forest.Minimal.Payment.Handlers;

public sealed class CreateProductHandler(ForestContext context, IProvider provider, PaymentOptions options) : IHandler<CreateProductRequest, ProductResult>
{
    public async Task<Result<ProductResult>> HandlerAsync(CreateProductRequest request, CancellationToken token)
    {
        EntityId elementId = request.ElementId;
        var movie = await context.Movies.FirstOrDefaultAsync(x => x.Key == elementId, token);
        if (movie is null) return Result.NotFound();

        ProviderProduct providerProduct;
        try
        {
            providerProduct = await provider.CreateProductAsync(new ProviderProductRequest(
                movie.Name,
                movie.Detail.Description,
                request.Price,
                options.Currency), token);
        }
        catch (ProviderException)
        {
            return Result.Error("No se pudo crear el producto en el proveedor de pagos.");
        }

        var product = new Product
        {
            Price = request.Price,
            ElementId = movie.Key,
            State = ProductState.Stock,
            Currency = options.Currency,
            ProviderProductId = providerProduct.ProductId,
            ProviderPriceId = providerProduct.PriceId
        };

        context.Products.Add(product);
        await context.SaveChangesAsync(token);

        return Result.Success(new ProductResult(
            product.Key.Value,
            product.ElementId.Value,
            movie.Name,
            movie.Detail.Description,
            product.Price,
            product.Currency,
            product.State.ToString()));
    }
}

public sealed record CreateProductRequest(Guid ElementId, decimal Price);
