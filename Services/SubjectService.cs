using MongoDB.Driver;
using StudentRatingMongo.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentRatingMongo.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly IMongoCollection<Subject> _subjects;

        public SubjectService(IMongoDatabase database)
        {
            _subjects = database.GetCollection<Subject>("Subjects");
        }

        public Task<List<Subject>> GetSubjectsAsync()
        {
            return _subjects.Find(s => true).ToListAsync();
        }

        public Task<Subject> GetSubjectAsync(string id)
        {
            return _subjects.Find(s => s.Id == id).FirstOrDefaultAsync();
        }

        public async Task SaveSubjectAsync(Subject subject)
        {
            if (string.IsNullOrEmpty(subject.Id))
            {
                await _subjects.InsertOneAsync(subject);
            }
            else
            {
                await _subjects.ReplaceOneAsync(s => s.Id == subject.Id, subject);
            }
        }

        public async Task DeleteSubjectAsync(Subject subject)
        {
            await _subjects.DeleteOneAsync(s => s.Id == subject.Id);
        }
    }
}
