using System;
using System.Collections.Generic;

namespace Skoldatabas3.Models;

public partial class GradeLevel
{
    public int GradeLevelId { get; set; }

    public string LevelNumber { get; set; } = null!;

    public string LevelName { get; set; } = null!;
}
