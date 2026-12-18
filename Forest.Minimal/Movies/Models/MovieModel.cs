namespace Forest.Minimal.Movies.Models;

public sealed class MovieModel : EntityBase, IMovie
{
    public required string Name { get; set; }
    public required MovieDetail Detail { get; init; }
    public MovieState State { get; set; } = MovieState.Premiere;
}