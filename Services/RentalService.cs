using Microsoft.EntityFrameworkCore;
using TP1_ASP_Core.Models;
using TP1_ASP_Core.Repositories;
using TP1_ASP_Core.ViewModels;

namespace TP1_ASP_Core.Services;

public record RentalResult(bool Success, string? Error = null);

public class RentalService : IRentalService
{
    private readonly IMovieRepository _movies;
    private readonly IGenericRepository<Rental> _rentals;
    private readonly IGenericRepository<Customer> _customers;

    public RentalService(IMovieRepository movies, IGenericRepository<Rental> rentals, IGenericRepository<Customer> customers)
    {
        _movies = movies;
        _rentals = rentals;
        _customers = customers;
    }

    public async Task<RentalResult> RentAsync(int movieId, int customerId)
    {
        if (await _customers.GetByIdAsync(customerId) == null)
            return new RentalResult(false, "Client introuvable.");

        if (!await _movies.TryReserveAsync(movieId))
            return new RentalResult(false, "Ce film n'est pas disponible.");

        try
        {
            await _rentals.AddAsync(new Rental { MovieId = movieId, CustomerId = customerId });
            await _rentals.SaveChangesAsync();
            return new RentalResult(true);
        }
        catch (Exception)
        {
            await _movies.ReleaseAsync(movieId);
            return new RentalResult(false, "La location a échoué, le film a été remis à disposition.");
        }
    }

    public async Task<List<RentalHistoryItem>> GetRentalHistoryAsync(int customerId)
    {
        var rentals = await _rentals.Query()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt)
            .ToListAsync();

        var movieIds = rentals.Select(r => r.MovieId).Distinct().ToList();
        var titles = await _movies.Query()
            .Where(m => movieIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => m.Name);

        return rentals
            .Select(r => new RentalHistoryItem(r.Id, titles.GetValueOrDefault(r.MovieId, $"Film introuvable (#{r.MovieId})"), r.RentedAt))
            .ToList();
    }

    public Task<List<Rental>> GetLastRentalsAsync(int customerId, int n)
        => _rentals.Query()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt)
            .Take(n)
            .ToListAsync();

    public async Task<List<MovieRentalCount>> GetMostRentedMoviesAsync(int top)
    {
        var counts = await _rentals.Query()
            .GroupBy(r => r.MovieId)
            .Select(g => new { MovieId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(top)
            .ToListAsync();

        var ids = counts.Select(x => x.MovieId).ToList();
        var titles = await _movies.Query()
            .Where(m => ids.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => m.Name);

        return counts
            .Select(x => new MovieRentalCount(titles.GetValueOrDefault(x.MovieId, $"Film #{x.MovieId}"), x.Count))
            .ToList();
    }

    public async Task<List<Movie>> GetNeverRentedMoviesAsync()
    {
        var rentedIds = await _rentals.Query().Select(r => r.MovieId).Distinct().ToListAsync();
        var allIds = await _movies.Query().Select(m => m.Id).ToListAsync();

        var neverRentedIds = allIds.Except(rentedIds).ToList();

        return await _movies.Query()
            .Where(m => neverRentedIds.Contains(m.Id))
            .ToListAsync();
    }

    public async Task<double> GetAverageRentalsPerCustomerAsync()
        => await _customers.Query()
            .Select(c => (double?)c.Rentals.Count())
            .AverageAsync() ?? 0;
}