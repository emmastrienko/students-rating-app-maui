using StudentRatingMongo.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentRatingMongo.Services
{
    public interface IStudentService
    {
        Task<List<Student>> GetStudentsAsync();
        Task<Student> GetStudentAsync(string id);
        Task SaveStudentAsync(Student student);
        Task DeleteStudentAsync(Student student);
    }
}
