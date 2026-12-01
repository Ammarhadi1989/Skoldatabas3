using System;
using System.Collections.Generic;

namespace Skoldatabas3.Models;

public partial class Personal
{
    public int PersonalId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Position { get; set; } = null!;

    public DateOnly? HireDate { get; set; }

    public decimal? Salary { get; set; }

    public int? DepartmentId { get; set; }

    public virtual ICollection<ClassMentor> ClassMentors { get; set; } = new List<ClassMentor>();

    public virtual Department? Department { get; set; }

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
