using MongoDB.Driver;
using StudentRatingMongo.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentRatingMongo.Services
{
    public class StudentService : IStudentService
    {
        private readonly IMongoCollection<Student> _students;

        public StudentService(IMongoDatabase database)
        {
            _students = database.GetCollection<Student>("Students");
        }

        public Task<List<Student>> GetStudentsAsync()
        {
            return _students.Find(s => true).ToListAsync();
        }

        public Task<Student> GetStudentAsync(string id)
        {
            return _students.Find(s => s.Id == id).FirstOrDefaultAsync();
        }

        public async Task SaveStudentAsync(Student student)
        {
            if (string.IsNullOrEmpty(student.Id))
            {
                await _students.InsertOneAsync(student);
            }
            else
            {
                await _students.ReplaceOneAsync(s => s.Id == student.Id, student);
            }
        }

        public async Task DeleteStudentAsync(Student student)
        {
            await _students.DeleteOneAsync(s => s.Id == student.Id);
        }
    }
}
