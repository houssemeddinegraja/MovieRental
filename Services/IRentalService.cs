using TP1_ASP_Core.Models;
using TP1_ASP_Core.ViewModels;

namespace TP1_ASP_Core.Services;

public interface IRentalService
{
    Task<RentalResult> RentAsync(int movieId, int customerId);
    Task<List<RentalHistoryItem>> GetRentalHistoryAsync(int customerId);
    Task<List<Rental>> GetLastRentalsAsync(int customerId, int n);
    Task<List<MovieRentalCount>> GetMostRentedMoviesAsync(int top);
    Task<List<Movie>> GetNeverRentedMoviesAsync();
    Task<double> GetAverageRentalsPerCustomerAsync();
}