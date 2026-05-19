using System.ComponentModel.DataAnnotations;

namespace UniversityTasksDbFirstApi.DTOs;

public class GradeSubmissionDto
{
    [Range(0, double.MaxValue)]
    public decimal Score { get; set; }

    public string? Feedback { get; set; }
}
