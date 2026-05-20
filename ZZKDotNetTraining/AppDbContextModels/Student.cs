using System;
using System.Collections.Generic;

namespace ZZKDotNetTraining.AppDbContextModels;

public partial class Student
{
    internal bool DeleteFlag;

    public int StudentId { get; set; }

    public string StudentName { get; set; } = null!;

    public int Age { get; set; }

    public string Gender { get; set; } = null!;

    public string Address { get; set; } = null!;
}
