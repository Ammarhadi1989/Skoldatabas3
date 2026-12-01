using System;
using System.Collections.Generic;

namespace Skoldatabas3.Models;

public partial class ClassMentor
{
    public int ClassMentorId { get; set; }

    public int ClassId { get; set; }

    public int PersonalId { get; set; }

    public virtual Class Class { get; set; } = null!;

    public virtual Personal Personal { get; set; } = null!;
}
