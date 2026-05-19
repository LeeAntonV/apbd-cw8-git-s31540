using System;
using System.Collections.Generic;

namespace UniversityTasksDbFirstApi.Models;

public partial class Assignment
{
    public int IdAssignment { get; set; }

    public int IdCourse { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime DueDate { get; set; }

    public decimal MaxPoints { get; set; }

    public bool IsPublished { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Course IdCourseNavigation { get; set; } = null!;

    public virtual ICollection<Submission> Submissions { get; set; } = new List<Submission>();
}
