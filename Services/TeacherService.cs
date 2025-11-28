using MongoDB.Driver;
using StudentRatingMongo.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentRatingMongo.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly IMongoCollection<Teacher> _teachers;

        public TeacherService(IMongoDatabase database)
        {
            _teachers = database.GetCollection<Teacher>("Teachers");
        }

        public Task<List<Teacher>> GetTeachersAsync()
        {
            return _teachers.Find(t => true).ToListAsync();
        }

        public Task<Teacher> GetTeacherAsync(string id)
        {
            return _teachers.Find(t => t.Id == id).FirstOrDefaultAsync();
        }

        public async Task SaveTeacherAsync(Teacher teacher)
        {
            if (string.IsNullOrEmpty(teacher.Id))
            {
                await _teachers.InsertOneAsync(teacher);
            }
            else
            {
                await _teachers.ReplaceOneAsync(t => t.Id == teacher.Id, teacher);
            }
        }

        public async Task DeleteTeacherAsync(Teacher teacher)
        {
            await _teachers.DeleteOneAsync(t => t.Id == teacher.Id);
        }
    }
}
