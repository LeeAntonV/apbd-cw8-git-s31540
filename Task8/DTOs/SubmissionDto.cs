namespace UniversityTasksDbFirstApi.DTOs;

public class SubmissionDto
{
    public int SubmissionId { get; set; }

    public StudentShortDto Student { get; set; } = null!;

    public AssignmentShortDto Assignment { get; set; } = null!;

    public string RepositoryUrl { get; set; } = null!;

    public string Status { get; set; } = null!;

    public decimal? Score { get; set; }

    public string? Feedback { get; set; }
}

public class StudentShortDto
{
    public int StudentId { get; set; }

    public string IndexNumber { get; set; } = null!;

    public string FullName { get; set; } = null!;
}

public class AssignmentShortDto
{
    public int AssignmentId { get; set; }

    public string Title { get; set; } = null!;

    public decimal MaxPoints { get; set; }
}
