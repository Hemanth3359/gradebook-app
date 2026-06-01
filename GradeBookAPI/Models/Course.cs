using System;
using System.Collections.Generic;

namespace GradeBookAPI.Models;

public partial class Course
{
    public int CourseId { get; set; }

    public string CourseName { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
