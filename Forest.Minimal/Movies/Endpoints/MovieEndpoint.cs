using System.Collections.Immutable;
using Forest.Minimal.Common.Endpoints.Abstractions;
using Forest.Minimal.Common.Endpoints.Filters;
using Forest.Minimal.Movies.Handlers;
using Forest.Minimal.Movies.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Forest.Minimal.Movies.Endpoints;

public sealed class MovieEndpoint : IEndpoint
{
    public IEndpointRouteBuilder Map(IEndpointRouteBuilder builder)
    {
        var endp = builder.MapGroup("movies").WithTags("Movies");

        endp.MapPost("search", List)
            .Accepts<QueryFilterRequest>("application/json")
            .Produces<ImmutableArray<MovieResult>>(StatusCodes.Status200OK);

        endp.MapGet("{movieId:guid}", Get)
            .Produces<MovieResult>(StatusCodes.Status200OK)
            .Produces<Problem>(StatusCodes.Status404NotFound, Problem.ContentType);

        endp.MapPost("", Create)
            .Accepts<CreateMovieRequest>("multipart/form-data")
            .AddEndpointFilter<ValidationFilter<CreateMovieRequest>>()
            .RequireAuthorization(Polices.Admin)
            .Produces<MovieResult>(StatusCodes.Status200OK)
            .Produces<Problem>(StatusCodes.Status400BadRequest, Problem.ContentType)
            .Produces<Problem>(StatusCodes.Status401Unauthorized, Problem.ContentType)
            .Produces<Problem>(StatusCodes.Status403Forbidden, Problem.ContentType);

        endp.MapPut("{movieId:guid}", Update)
            .Accepts<UpdateMovieRequest>("multipart/form-data")
            .AddEndpointFilter<ValidationFilter<UpdateMovieRequest>>()
            .RequireAuthorization(Polices.Admin)
            .Produces<MovieResult>(StatusCodes.Status200OK)
            .Produces<Problem>(StatusCodes.Status400BadRequest, Problem.ContentType)
            .Produces<Problem>(StatusCodes.Status401Unauthorized, Problem.ContentType)
            .Produces<Problem>(StatusCodes.Status403Forbidden, Problem.ContentType)
            .Produces<Problem>(StatusCodes.Status404NotFound, Problem.ContentType);

        endp.MapDelete("{movieId:guid}", Delete)
            .RequireAuthorization(Polices.Admin)
            .Produces(StatusCodes.Status200OK)
            .Produces<Problem>(StatusCodes.Status401Unauthorized, Problem.ContentType)
            .Produces<Problem>(StatusCodes.Status403Forbidden, Problem.ContentType)
            .Produces<Problem>(StatusCodes.Status404NotFound, Problem.ContentType);

        return endp;
    }

    private async Task<Ok<ImmutableArray<MovieResult>>> List(QueryFilterRequest request, IHandler<QueryFilterRequest, ImmutableArray<MovieResult>> handler, CancellationToken token)
    {
        var result = await handler.HandlerAsync(request, token);
        return TypedResults.Ok(result.Value);
    }

    private async Task<Results<Ok<MovieResult>, Problem>> Get(Guid movieId, IHandler<EntityId, MovieResult> handler, CancellationToken token)
    {
        var result = await handler.HandlerAsync(movieId, token);
        return result.IsSuccess ? TypedResults.Ok(result.Value) : new Problem(StatusCodes.Status404NotFound, "Película no encontrada", "No existe una película con ese identificador.");
    }

    private async Task<Ok<MovieResult>> Create([FromForm] CreateMovieRequest request, IHandler<CreateMovieRequest, MovieResult> handler, CancellationToken token)
    {
        var result = await handler.HandlerAsync(request, token);
        return TypedResults.Ok(result.Value);
    }

    private async Task<Results<Ok<MovieResult>, Problem>> Update(Guid movieId, [FromForm] UpdateMovieRequest request, IHandler<UpdateMovieQuery, MovieResult> handler, CancellationToken token)
    {
        var result = await handler.HandlerAsync(new(movieId, request), token);
        return result.IsSuccess ? TypedResults.Ok(result.Value) : new Problem(StatusCodes.Status404NotFound, "Película no encontrada", "No existe una película con ese identificador.");
    }

    private async Task<Results<Ok, Problem>> Delete(Guid movieId, IRequestHandler<EntityId> handler, CancellationToken token)
    {
        var result = await handler.HandlerAsync(movieId, token);
        return result.IsSuccess ? TypedResults.Ok() : new Problem(StatusCodes.Status404NotFound, "Película no encontrada", "No existe una película con ese identificador.");
    }
}
