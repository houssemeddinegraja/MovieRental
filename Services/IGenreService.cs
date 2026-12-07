using TP1_ASP_Core.Models;

namespace TP1_ASP_Core.Services;

public interface IGenreService
{
    Task<List<Genre>> GetAllAsync();
    Task CreateAsync(Genre genre);
}