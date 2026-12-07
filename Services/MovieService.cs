using Microsoft.EntityFrameworkCore;
using TP1_ASP_Core.Models;
using TP1_ASP_Core.Repositories;
using TP1_ASP_Core.ViewModels;

namespace TP1_ASP_Core.Services;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _movies;
    private readonly IGenericRepository<Genre> _genres;
    private readonly IReviewRepository _reviews;

    public MovieService(IMovieRepository movies, IGenericRepository<Genre> genres, IReviewRepository reviews)
    {
        _movies = movies;
        _genres = genres;
        _reviews = reviews;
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
        var pageQuery = query.Skip((page - 1) * pageSize).Take(pageSize);
        Console.WriteLine(pageQuery.ToQueryString());
        var items = await pageQuery.ToListAsync();

        return new PagedResult<Movie>(items, total);
    }

    public Task<List<MovieListItemVm>> GetMovieListAsync()
        => _movies.Query()
            .Select(m => new MovieListItemVm(m.Name, m.Genre!.Name, m.IsAvailable))
            .ToListAsync();

    public async Task<List<GenreMovieCount>> GetMovieCountByGenreAsync()
    {
        var counts = await _movies.Query()
            .GroupBy(m => m.GenreId)
            .Select(g => new { GenreId = g.Key, Count = g.Count() })
            .ToListAsync();

        var genres = await _genres.GetAllAsync();

        return genres
            .Select(g => new GenreMovieCount(g.Name, counts.FirstOrDefault(c => c.GenreId == g.Id)?.Count ?? 0))
            .OrderByDescending(x => x.Count)
            .ToList();
    }

    public Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable)
    {
        var query = _movies.QueryWithGenre();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var k = keyword.Trim().ToLower();
            query = query.Where(m => m.Name.ToLower().Contains(k));
        }
        if (genreId.HasValue)
            query = query.Where(m => m.GenreId == genreId.Value);
        if (onlyAvailable)
            query = query.Where(m => m.IsAvailable);

        return query.OrderBy(m => m.Name).ToListAsync();
    }

    public Task<bool> CanDeleteGenreAsync(Guid genreId)
        => _movies.Query().AllAsync(m => m.GenreId != genreId);

    public async Task<List<Movie>> GetAvailableByGenrePagedTooEarlyAsync(Guid genreId, int page, int pageSize)
    {
        var baseQuery = _movies.QueryWithGenre();
        Console.WriteLine(baseQuery.ToQueryString());

        var all = await baseQuery.ToListAsync();

        return all
            .Where(m => m.GenreId == genreId && m.IsAvailable)
            .OrderBy(m => m.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }

    public async Task<PagedResult<Movie>> GetPagedAsync(string? sortOrder, int page, int pageSize)
    {
        pageSize = Math.Clamp(pageSize, 1, 50);

        IQueryable<Movie> query = sortOrder switch
        {
            "name" => _movies.QueryWithGenre().OrderBy(m => m.Name),
            "name_desc" => _movies.QueryWithGenre().OrderByDescending(m => m.Name),
            "genre" => _movies.QueryWithGenre().OrderBy(m => m.Genre!.Name),
            "genre_desc" => _movies.QueryWithGenre().OrderByDescending(m => m.Genre!.Name),
            _ => _movies.QueryWithGenre().OrderBy(m => m.Id)
        };

        var total = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<Movie>(items, total, page);
    }

    public Task<Movie?> GetByIdAsync(int id)
        => _movies.QueryWithGenre().FirstOrDefaultAsync(m => m.Id == id);

    public async Task<MovieDetailsViewModel?> GetDetailsAsync(int id)
    {
        var movie = await GetByIdAsync(id);
        if (movie == null) return null;

        var reviews = await _reviews.GetByMovieAsync(id);
        return new MovieDetailsViewModel
        {
            Movie = movie,
            Reviews = reviews,
            AverageRating = reviews.Count > 0 ? reviews.Average(r => r.Rating) : 0
        };
    }

    public async Task<List<Genre>> GetGenresAsync()
        => (await _genres.GetAllAsync()).ToList();

    public async Task CreateAsync(Movie movie)
    {
        movie.IsAvailable = true;
        await _movies.AddAsync(movie);
        await _movies.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Movie movie)
    {
        var existing = await _movies.GetByIdAsync(movie.Id);
        if (existing == null) return false;

        existing.Name = movie.Name;
        existing.ImageUrl = movie.ImageUrl;
        existing.GenreId = movie.GenreId;
        await _movies.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _movies.GetByIdAsync(id);
        if (existing == null) return false;

        _movies.Remove(existing);
        await _movies.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AddReviewAsync(int movieId, string author, int rating, string? comment, string? tags)
    {
        if (string.IsNullOrWhiteSpace(author) || rating < 1 || rating > 5)
            return false;

        await _reviews.AddAsync(new Review
        {
            MovieId = movieId,
            Author = author,
            Rating = rating,
            Comment = comment,
            Tags = (tags ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList()
        });
        return true;
    }
}