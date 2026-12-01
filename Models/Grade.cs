using System;
using System.Collections.Generic;

namespace Skoldatabas3.Models;

public partial class Grade
{
    public int GradeId { get; set; }

    public int StudentId { get; set; }

    public int SubjectId { get; set; }

    public int TeacherId { get; set; }

    public string? GradeValue { get; set; }

    public DateOnly GradeDate { get; set; }

    public virtual Student Student { get; set; } = null!;

    public virtual Subject Subject { get; set; } = null!;

    public virtual Personal Teacher { get; set; } = null!;
}
