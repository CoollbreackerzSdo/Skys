using System.Threading.Channels;
using Forest.Minimal.Movies.Models;
using RustfsClient.Abstractions;

namespace Forest.Minimal.Movies.Handlers;

public sealed class UpdateMovieHandler(ForestContext context, IRustfsObjectStorageClient client, [FromKeyedServices(StorageHelper.CleanerChannel)] Channel<string> cleaner) : IHandler<UpdateMovieQuery, MovieResult>
{
    public async Task<Result<MovieResult>> HandlerAsync(UpdateMovieQuery request, CancellationToken token)
    {
        var movie = await context.Movies.FirstOrDefaultAsync(x => x.Key == request.MovieId, token);
        if (movie is null) return Result.NotFound();

        if (!string.IsNullOrWhiteSpace(request.Request.Name))
            movie.Name = request.Request.Name;
        if (!string.IsNullOrWhiteSpace(request.Request.Description))
            movie.Detail.Description = request.Request.Description;
        if (request.Request.State is { } state)
            movie.State = state;

        string? oldPhoto = null;
        if (request.Request.Photo is not null)
        {
            oldPhoto = movie.Detail.Photo;
            movie.Detail.Photo = await client.UploadAsync(request.Request.Photo, token);
        }

        await context.SaveChangesAsync(token);

        if (!string.IsNullOrEmpty(oldPhoto)) cleaner.Writer.TryWrite(oldPhoto);

        return Result.Success(new MovieResult(movie.Key.Value, movie.Name, movie.Detail.Description, movie.Detail.Photo, movie.State.ToString()));
    }
}

public sealed record UpdateMovieQuery(EntityId MovieId, UpdateMovieRequest Request);

public sealed record UpdateMovieRequest(string? Name, string? Description, MovieState? State, IFormFile? Photo);