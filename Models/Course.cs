using System;
using System.Collections.Generic;

namespace SchoolApi.Models;

// SCAFFOLDED from table dbo.Courses (DB First).
public partial class Course
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public int Credits { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual AppUser? CreatedByUser { get; set; }
}
