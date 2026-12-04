using SchoolApi.Models;

namespace SchoolApi.Data;

public interface ICourseRepository
{
    Task<List<Course>> GetAllAsync();
    Task<Course?> GetByIdAsync(int id);
    Task<Course> AddAsync(Course course);
    Task<bool> UpdateAsync(Course course);   // false if not found
    Task<bool> DeleteAsync(int id);          // false if not found
}
