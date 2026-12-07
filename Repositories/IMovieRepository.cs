using TP1_ASP_Core.Models;

namespace TP1_ASP_Core.Repositories;

public interface IMovieRepository : IGenericRepository<Movie>
{
    Task<List<Movie>> GetByGenreAsync(Guid genreId);
    Task<List<Movie>> GetAvailableAsync();
    IQueryable<Movie> QueryWithGenre();
    Task<bool> TryReserveAsync(int movieId);
    Task ReleaseAsync(int movieId);
}