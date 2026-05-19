using System;

namespace UniversityTasksDbFirstApi.Models;

public partial class Enrollment
{
    public int IdEnrollment { get; set; }

    public int IdStudent { get; set; }

    public int IdCourse { get; set; }

    public string Status { get; set; } = null!;

    public DateTime EnrolledAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public virtual Course IdCourseNavigation { get; set; } = null!;

    public virtual Student IdStudentNavigation { get; set; } = null!;
}
