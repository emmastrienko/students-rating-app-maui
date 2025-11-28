using StudentRatingMongo.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentRatingMongo.Services
{
    public interface ITeacherService
    {
        Task<List<Teacher>> GetTeachersAsync();
        Task<Teacher> GetTeacherAsync(string id);
        Task SaveTeacherAsync(Teacher teacher);
        Task DeleteTeacherAsync(Teacher teacher);
    }
}
