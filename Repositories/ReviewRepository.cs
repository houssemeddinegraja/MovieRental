using MongoDB.Driver;
using TP1_ASP_Core.Models;

namespace TP1_ASP_Core.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewRepository(IMongoDatabase mongo)
    {
        _reviews = mongo.GetCollection<Review>("reviews");
    }

    public Task<List<Review>> GetByMovieAsync(int movieId)
        => _reviews.Find(r => r.MovieId == movieId)
            .SortByDescending(r => r.CreatedAt)
            .ToListAsync();

    public Task AddAsync(Review review) => _reviews.InsertOneAsync(review);

    public async Task<double> GetAverageRatingAsync(int movieId)
    {
        var reviews = await GetByMovieAsync(movieId);
        return reviews.Count > 0 ? reviews.Average(r => r.Rating) : 0;
    }
}