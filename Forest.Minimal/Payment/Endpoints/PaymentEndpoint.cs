using System.Collections.Immutable;
using System.Text;
using Forest.Minimal.Account.Services.Session;
using Forest.Minimal.Common.Endpoints.Abstractions;
using Forest.Minimal.Common.Endpoints.Filters;
using Forest.Minimal.Payment.Handlers;
using Forest.Minimal.Payment.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Forest.Minimal.Payment.Endpoints;

public sealed class PaymentEndpoint : IEndpoint
{
    public IEndpointRouteBuilder Map(IEndpointRouteBuilder builder)
    {
        var endp = builder.MapGroup("payments").WithTags("Payments");

        endp.MapGet("products", ListProducts)
            .Produces<ImmutableArray<ProductResult>>(StatusCodes.Status200OK);

        endp.MapPost("products", CreateProduct)
            .Accepts<CreateProductRequest>("application/json")
            .AddEndpointFilter<ValidationFilter<CreateProductRequest>>()
            .RequireAuthorization(Polices.Admin)
            .Produces<ProductResult>(StatusCodes.Status200OK)
            .Produces<Problem>(StatusCodes.Status400BadRequest, Problem.ContentType)
            .Produces<Problem>(StatusCodes.Status401Unauthorized, Problem.ContentType)
            .Produces<Problem>(StatusCodes.Status403Forbidden, Problem.ContentType)
            .Produces<Problem>(StatusCodes.Status404NotFound, Problem.ContentType);

        endp.MapPost("checkout", Checkout)
            .Accepts<CreateCheckoutRequest>("application/json")
            .AddEndpointFilter<ValidationFilter<CreateCheckoutRequest>>()
            .RequireAuthorization(AuthHelper.DefaultPolicy)
            .Produces<CheckoutResult>(StatusCodes.Status200OK)
            .Produces<Problem>(StatusCodes.Status400BadRequest, Problem.ContentType)
            .Produces<Problem>(StatusCodes.Status401Unauthorized, Problem.ContentType)
            .Produces<Problem>(StatusCodes.Status404NotFound, Problem.ContentType);

        endp.MapPost("webhook", Webhook)
            .AllowAnonymous()
            .Produces(StatusCodes.Status200OK)
            .Produces<Problem>(StatusCodes.Status400BadRequest, Problem.ContentType);

        endp.MapGet("purchases", GetPurchases)
            .RequireAuthorization(AuthHelper.DefaultPolicy)
            .Produces<ImmutableArray<PurchaseResult>>(StatusCodes.Status200OK)
            .Produces<Problem>(StatusCodes.Status401Unauthorized, Problem.ContentType);

        return endp;
    }

    private async Task<Ok<ImmutableArray<ProductResult>>> ListProducts(
        [AsParameters] QueryFilterRequest request,
        IHandler<QueryFilterRequest, ImmutableArray<ProductResult>> handler,
        CancellationToken token)
    {
        var result = await handler.HandlerAsync(request, token);
        return TypedResults.Ok(result.Value);
    }

    private async Task<Results<Ok<ProductResult>, Problem>> CreateProduct(
        CreateProductRequest request,
        IHandler<CreateProductRequest, ProductResult> handler,
        CancellationToken token)
    {
        var result = await handler.HandlerAsync(request, token);
        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : new Problem(StatusCodes.Status404NotFound, "Película no encontrada", "No existe una película con ese identificador.");
    }

    private async Task<Results<Ok<CheckoutResult>, Problem>> Checkout(
        CreateCheckoutRequest request,
        IHandler<CreateCheckoutRequest, CheckoutResult> handler,
        CancellationToken token)
    {
        var result = await handler.HandlerAsync(request, token);
        if (result.IsSuccess) return TypedResults.Ok(result.Value);

        return result.Status switch
        {
            ResultStatus.NotFound => new Problem(StatusCodes.Status404NotFound, "Producto no disponible", "Uno o más productos no existen o no están disponibles."),
            ResultStatus.Unauthorized => new Problem(StatusCodes.Status401Unauthorized, "Usuario no encontrado", "No existe un usuario con ese identificador."),
            _ => new Problem(StatusCodes.Status400BadRequest, "Pago no disponible", result.Errors.FirstOrDefault() ?? "No se pudo iniciar el pago.")
        };
    }

    private async Task<Results<Ok<ImmutableArray<PurchaseResult>>, Problem>> GetPurchases(
        ICurrentUser currentUser,
        IHandler<EntityId, ImmutableArray<PurchaseResult>> handler,
        CancellationToken token)
    {
        if (currentUser.UserId is not { } userId)
            return new Problem(StatusCodes.Status401Unauthorized, "Token inválido", "El token no contiene un identificador de usuario legible.");

        var result = await handler.HandlerAsync(userId, token);
        return TypedResults.Ok(result.Value);
    }

    private async Task<Results<Ok, Problem>> Webhook(
        HttpRequest request,
        IHandler<PaymentWebhookRequest, bool> handler,
        CancellationToken token)
    {
        using var reader = new StreamReader(request.Body, Encoding.UTF8);
        var payload = await reader.ReadToEndAsync(token);
        var signature = request.Headers["Stripe-Signature"].ToString();

        if (string.IsNullOrWhiteSpace(payload) || string.IsNullOrWhiteSpace(signature))
            return new Problem(StatusCodes.Status400BadRequest, "Solicitud inválida", "El webhook no contiene el cuerpo o la firma requeridos.");

        var result = await handler.HandlerAsync(new PaymentWebhookRequest(payload, signature), token);
        return result.IsSuccess
            ? TypedResults.Ok()
            : new Problem(StatusCodes.Status400BadRequest, "Webhook inválido", result.Errors.FirstOrDefault() ?? "No se pudo procesar el webhook.");
    }
}
