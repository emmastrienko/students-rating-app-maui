using StudentRatingMongo.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentRatingMongo.Services
{
    public interface ISubjectService
    {
        Task<List<Subject>> GetSubjectsAsync();
        Task<Subject> GetSubjectAsync(string id);
        Task SaveSubjectAsync(Subject subject);
        Task DeleteSubjectAsync(Subject subject);
    }
}
