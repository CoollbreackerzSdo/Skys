using Forest.Minimal.Common.Handlers;
using Forest.Minimal.Movies.Models;
using RustfsClient.Abstractions;

namespace Forest.Minimal.Movies.Handlers;

public sealed class CreateMovieHandler(ForestContext context, IRustfsObjectStorageClient client) : IHandler<CreateMovieRequest, MovieResult>
{
    public async Task<Result<MovieResult>> HandlerAsync(CreateMovieRequest request, CancellationToken token)
    {
        var photo = await client.UploadAsync(request.Photo!, token);

        var movie = new MovieModel
        {
            Name = request.Name,
            State = request.State,
            Detail = new MovieDetail
            {
                Photo = photo,
                Description = request.Description
            }
        };

        context.Movies.Add(movie);
        await context.SaveChangesAsync(token);

        return Result.Success(new MovieResult(movie.Key.Value, movie.Name, movie.Detail.Description, movie.Detail.Photo, movie.State.ToString()));
    }
}

public sealed record CreateMovieRequest(string Name, string Description)
{
    public MovieState State { get; set; } = MovieState.Premiere;
    public IFormFile? Photo { get; set; }
}
