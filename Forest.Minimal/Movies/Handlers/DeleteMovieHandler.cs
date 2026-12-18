using Forest.Minimal.Common.Handlers;

namespace Forest.Minimal.Movies.Handlers;

public sealed class DeleteMovieHandler(ForestContext context) : IRequestHandler<EntityId>
{
    public async Task<Result> HandlerAsync(EntityId request, CancellationToken token)
        => await context.Movies.Where(x => x.Key == request).ExecuteDeleteAsync(token) > 0 ? Result.Success() : Result.NoContent();
}
