
using Forest.Minimal.Movies.Models;

namespace Forest.Minimal.Movies.Handlers;

public sealed class GetMovieHandler(ForestContext context) : IHandler<EntityId, MovieResult>
{
    public async Task<Result<MovieResult>> HandlerAsync(EntityId request, CancellationToken token)
    {
        var movie = await context.Movies
            .AsNoTracking()
            .Where(x => x.Key == request)
            .Select(x => new MovieResult(x.Key.Value, x.Name, x.Detail.Description, x.Detail.Photo, x.State.ToString()))
            .FirstOrDefaultAsync(token);

        return movie is null ? Result.NotFound() : Result.Success(movie);
    }
}
