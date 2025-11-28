using MongoDB.Driver;
using StudentRatingMongo.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentRatingMongo.Services
{
    public class RatingService : IRatingService
    {
        private readonly IMongoCollection<Rating> _ratings;

        public RatingService(IMongoDatabase database)
        {
            _ratings = database.GetCollection<Rating>("Ratings");
        }

        public Task<List<Rating>> GetRatingsAsync()
        {
            return _ratings.Find(r => true).ToListAsync();
        }

        public Task<List<Rating>> GetRatingsByStudentAsync(string studentId)
        {
            return _ratings.Find(r => r.StudentId == studentId).ToListAsync();
        }

        public Task<Rating> GetRatingAsync(string id)
        {
            return _ratings.Find(r => r.Id == id).FirstOrDefaultAsync();
        }

        public async Task SaveRatingAsync(Rating rating)
        {
            if (string.IsNullOrEmpty(rating.Id))
            {
                await _ratings.InsertOneAsync(rating);
            }
            else
            {
                await _ratings.ReplaceOneAsync(r => r.Id == rating.Id, rating);
            }
        }

        public async Task DeleteRatingAsync(Rating rating)
        {
            await _ratings.DeleteOneAsync(r => r.Id == rating.Id);
        }
    }
}
