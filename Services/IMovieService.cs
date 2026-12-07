using TP1_ASP_Core.Models;
using TP1_ASP_Core.ViewModels;

namespace TP1_ASP_Core.Services;

public interface IMovieService
{
    Task<List<Movie>> GetMoviesOfGenreAsync(Guid genreId);
    Task<List<Movie>> GetAllOrderedAsync();
    Task<List<Movie>> GetByGenreIdAsync(Guid genreId);
    Task<PagedResult<Movie>> GetAvailableByGenrePagedAsync(Guid genreId, string? sortOrder, int page, int pageSize);
    Task<List<MovieListItemVm>> GetMovieListAsync();
    Task<List<GenreMovieCount>> GetMovieCountByGenreAsync();
    Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable);
    Task<bool> CanDeleteGenreAsync(Guid genreId);
    Task<List<Movie>> GetAvailableByGenrePagedTooEarlyAsync(Guid genreId, int page, int pageSize);
}