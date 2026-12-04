using Microsoft.EntityFrameworkCore;
using SchoolApi.Models;

namespace SchoolApi.Data;

public class CourseRepository : ICourseRepository
{
    private readonly SchoolDbContext _db;
    public CourseRepository(SchoolDbContext db) => _db = db;

    public Task<List<Course>> GetAllAsync() =>
        _db.Courses.AsNoTracking().OrderBy(c => c.Id).ToListAsync();

    public Task<Course?> GetByIdAsync(int id) =>
        _db.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

    public async Task<Course> AddAsync(Course course)
    {
        _db.Courses.Add(course);
        await _db.SaveChangesAsync();
        return course;
    }

    public async Task<bool> UpdateAsync(Course course)
    {
        var existing = await _db.Courses.FindAsync(course.Id);
        if (existing is null) return false;
        existing.Title = course.Title;
        existing.Description = course.Description;
        existing.Credits = course.Credits;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _db.Courses.FindAsync(id);
        if (existing is null) return false;
        _db.Courses.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}
