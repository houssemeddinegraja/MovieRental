using TP1_ASP_Core.Models;
using TP1_ASP_Core.Repositories;

namespace TP1_ASP_Core.Services;

public class GenreService : IGenreService
{
    private readonly IGenericRepository<Genre> _genres;

    public GenreService(IGenericRepository<Genre> genres)
    {
        _genres = genres;
    }

    public async Task<List<Genre>> GetAllAsync() => (await _genres.GetAllAsync()).ToList();

    public async Task CreateAsync(Genre genre)
    {
        await _genres.AddAsync(genre);
        await _genres.SaveChangesAsync();
    }
}