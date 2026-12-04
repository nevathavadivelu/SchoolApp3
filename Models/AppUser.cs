using System;
using System.Collections.Generic;

namespace SchoolApi.Models;

// SCAFFOLDED from table dbo.AppUsers (DB First). Regenerate with Scaffold-DbContext -Force;
// put validation/extra code in separate partial classes, not in this file.
public partial class AppUser
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public string Designation { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
