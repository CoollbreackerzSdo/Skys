namespace Forest.Minimal.Movies.Models;

public interface IMovie : IEnable
{
    string Name { get; }
    MovieDetail Detail { get; }
    MovieState State { get; }
}