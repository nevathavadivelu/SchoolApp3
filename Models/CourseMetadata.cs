using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace SchoolApi.Models;

// DB First tip: scaffolded classes are overwritten on re-scaffold, so extra validation lives here.
// [ModelMetadataType] links the annotations below to the scaffolded Course class.
[ModelMetadataType(typeof(CourseMetadata))]
public partial class Course { }

public class CourseMetadata
{
    [Required, StringLength(150)] public string Title { get; set; } = null!;
    [StringLength(500)] public string? Description { get; set; }
    [Range(1, 20)] public int Credits { get; set; }
}
