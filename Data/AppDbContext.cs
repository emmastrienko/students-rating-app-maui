using MongoDB.Driver;
using StudentRatingMongo.Models;

namespace StudentRatingMongo.Data
{
    public class AppDbContext
    {
        public AppDbContext(IMongoDatabase database)
        {
            Students = database.GetCollection<Student>("Students");
            Teachers = database.GetCollection<Teacher>("Teachers");
            Subjects = database.GetCollection<Subject>("Subjects");
            Ratings = database.GetCollection<Rating>("Ratings");
        }

        public IMongoCollection<Student> Students { get; }
        public IMongoCollection<Teacher> Teachers { get; }
        public IMongoCollection<Subject> Subjects { get; }
        public IMongoCollection<Rating> Ratings { get; }
    }
}
