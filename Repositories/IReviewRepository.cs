using TP1_ASP_Core.Models;

namespace TP1_ASP_Core.Repositories;

public interface IReviewRepository
{
    Task<List<Review>> GetByMovieAsync(int movieId);
    Task AddAsync(Review review);
    Task<double> GetAverageRatingAsync(int movieId);
}