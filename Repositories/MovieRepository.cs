using Microsoft.EntityFrameworkCore;
using TP1_ASP_Core.Data;
using TP1_ASP_Core.Models;

namespace TP1_ASP_Core.Repositories;

public class MovieRepository : GenericRepository<Movie>, IMovieRepository
{
    public MovieRepository(ApplicationDbContext context) : base(context) { }

    public IQueryable<Movie> QueryWithGenre()
        => _context.Set<Movie>().Include(m => m.Genre).AsNoTracking();

    public Task<List<Movie>> GetByGenreAsync(Guid genreId)
        => QueryWithGenre().Where(m => m.GenreId == genreId).ToListAsync();

    public Task<List<Movie>> GetAvailableAsync()
        => QueryWithGenre().Where(m => m.IsAvailable).ToListAsync();
}