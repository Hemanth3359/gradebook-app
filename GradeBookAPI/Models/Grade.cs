using System;
using System.Collections.Generic;

namespace GradeBookAPI.Models;

public partial class Grade
{
    public int GradeId { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public decimal? Score { get; set; }

    public DateOnly? DateRecorded { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual User Student { get; set; } = null!;
}
