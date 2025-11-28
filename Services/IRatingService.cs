using StudentRatingMongo.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentRatingMongo.Services
{
    public interface IRatingService
    {
        Task<List<Rating>> GetRatingsAsync();
        Task<List<Rating>> GetRatingsByStudentAsync(string studentId);
        Task<Rating> GetRatingAsync(string id);
        Task SaveRatingAsync(Rating rating);
        Task DeleteRatingAsync(Rating rating);
    }
}
