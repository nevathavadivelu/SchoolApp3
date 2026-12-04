using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolApi.Data;
using SchoolApi.Models;

namespace SchoolApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]                                   // any logged-in user can read
public class CoursesController : ControllerBase
{
    private readonly ICourseRepository _repo;
    public CoursesController(ICourseRepository repo) => _repo = repo;

    private static IActionResult DbError() =>
        new ObjectResult(new { message = "Database error." }) { StatusCode = 500 };

    private static bool IsInvalid(Course? c) =>
        c is null || string.IsNullOrWhiteSpace(c.Title) || c.Title.Length > 150 || c.Credits <= 0;

    private int? CurrentUserId() =>
        int.TryParse(User?.FindFirst("sub")?.Value, out var id) ? id : null;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try { return Ok(await _repo.GetAllAsync()); }
        catch (DbUpdateException) { return DbError(); }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0) return BadRequest(new { message = "Id must be positive." });
        try
        {
            var course = await _repo.GetByIdAsync(id);
            return course is null ? NotFound() : Ok(course);
        }
        catch (DbUpdateException) { return DbError(); }
    }

    [HttpPost]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Create([FromBody] Course? course)
    {
        if (IsInvalid(course)) return BadRequest(new { message = "Title (max 150) and positive credits are required." });
        try
        {
            course!.Id = 0;
            course.CreatedByUserId = CurrentUserId();
            var created = await _repo.AddAsync(course);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (DbUpdateException) { return DbError(); }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Update(int id, [FromBody] Course? course)
    {
        if (id <= 0 || IsInvalid(course)) return BadRequest(new { message = "Invalid course data." });
        try
        {
            course!.Id = id;
            return await _repo.UpdateAsync(course) ? NoContent() : NotFound();
        }
        catch (DbUpdateException) { return DbError(); }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0) return BadRequest(new { message = "Id must be positive." });
        try { return await _repo.DeleteAsync(id) ? NoContent() : NotFound(); }
        catch (DbUpdateException) { return DbError(); }
    }
}
