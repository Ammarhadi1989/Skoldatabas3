using System;
using System.Collections.Generic;

namespace Skoldatabas3.Models;

public partial class Class
{
    public int ClassId { get; set; }

    public string ClassName { get; set; } = null!;

    public virtual ICollection<ClassMentor> ClassMentors { get; set; } = new List<ClassMentor>();

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
