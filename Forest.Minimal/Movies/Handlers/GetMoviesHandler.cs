using System.Collections.Immutable;
using Forest.Minimal.Common.Handlers;
using Forest.Minimal.Movies.Models;

namespace Forest.Minimal.Movies.Handlers;

public sealed class GetMoviesHandler(ForestContext context) : IHandler<QueryFilterRequest, ImmutableArray<MovieResult>>
{
    public async Task<Result<ImmutableArray<MovieResult>>> HandlerAsync(QueryFilterRequest request, CancellationToken token)
    {
        var query = context.Movies.Take(request.Take).Skip(request.Skip);

        var queryOrder = request.Order switch
        {
            Order.Asc => query.OrderBy(x => x.Register),
            _ => query.OrderByDescending(x => x.Register)
        };

        return queryOrder.Select(x => new MovieResult(x.Key, x.Name, x.Detail.Description, x.Detail.Photo, x.State.ToString())).ToImmutableArray();
    }
}
