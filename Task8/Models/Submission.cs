using System;

namespace UniversityTasksDbFirstApi.Models;

public partial class Submission
{
    public int IdSubmission { get; set; }

    public int IdStudent { get; set; }

    public int IdAssignment { get; set; }

    public string RepositoryUrl { get; set; } = null!;

    public DateTime SubmittedAt { get; set; }

    public string Status { get; set; } = null!;

    public decimal? Score { get; set; }

    public string? Feedback { get; set; }

    public virtual Assignment IdAssignmentNavigation { get; set; } = null!;

    public virtual Student IdStudentNavigation { get; set; } = null!;
}
