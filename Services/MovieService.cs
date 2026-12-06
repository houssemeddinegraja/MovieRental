using Microsoft.EntityFrameworkCore;
using TP1_ASP_Core.Models;
using TP1_ASP_Core.Repositories;
using TP1_ASP_Core.ViewModels;

namespace TP1_ASP_Core.Services;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _movies;

    public MovieService(IMovieRepository movies)
    {
        _movies = movies;
    }

    public Task<List<Movie>> GetMoviesOfGenreAsync(Guid genreId)
        => _movies.QueryWithGenre()
            .Where(m => m.GenreId == genreId)
            .OrderBy(m => m.Name)
            .ToListAsync();

    public Task<List<Movie>> GetAllOrderedAsync()
        => _movies.QueryWithGenre()
            .OrderBy(m => m.Name)
            .ThenBy(m => m.Genre!.Name)
            .ToListAsync();

    public Task<List<Movie>> GetByGenreIdAsync(Guid genreId)
        => _movies.GetByGenreAsync(genreId);

    public async Task<PagedResult<Movie>> GetAvailableByGenrePagedAsync(
        Guid genreId, string? sortOrder, int page, int pageSize)
    {
        pageSize = Math.Clamp(pageSize, 1, 50);
        page = Math.Max(page, 1);

        var query = _movies.QueryWithGenre()
            .Where(m => m.GenreId == genreId && m.IsAvailable);

        query = sortOrder == "name_desc"
            ? query.OrderByDescending(m => m.Name)
            : query.OrderBy(m => m.Name);

        var total = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Movie>(items, total);
    }
}