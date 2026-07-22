using System;
using System.Collections.Generic;

namespace Task1.Models;

public partial class Course
{
    public int? TId { get; set; }

    public int CId { get; set; }

    public string? CName { get; set; }

    public string? CCode { get; set; }

    public int? Thours { get; set; }

    public virtual Teacher? TIdNavigation { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
