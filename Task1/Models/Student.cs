using System;
using System.Collections.Generic;

namespace Task1.Models;

public partial class Student
{
    public int SId { get; set; }

    public string? Fname { get; set; }

    public string? Lname { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
