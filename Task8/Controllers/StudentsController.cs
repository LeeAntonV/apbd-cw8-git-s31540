using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;

namespace UniversityTasksDbFirstApi.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController : ControllerBase
{
    private readonly UniversityTasksDbContext _context;

    public StudentsController(UniversityTasksDbContext context)
    {
        _context = context;
    }

    [HttpGet("{idStudent:int}/dashboard")]
    public async Task<ActionResult<StudentDashboardDto>> GetDashboard(int idStudent)
    {
        var dashboard = await _context.Students
            .AsNoTracking()
            .Where(s => s.IdStudent == idStudent)
            .Select(s => new StudentDashboardDto
            {
                StudentId = s.IdStudent,
                IndexNumber = s.IndexNumber,
                FullName = s.FirstName + " " + s.LastName,
                IsActive = s.IsActive,
                Enrollments = s.Enrollments
                    .OrderBy(e => e.IdCourseNavigation.Code)
                    .Select(e => new StudentEnrollmentDto
                    {
                        EnrollmentId = e.IdEnrollment,
                        CourseId = e.IdCourseNavigation.IdCourse,
                        CourseCode = e.IdCourseNavigation.Code,
                        CourseName = e.IdCourseNavigation.Name,
                        Status = e.Status
                    })
                    .ToList(),
                Submissions = s.Submissions
                    .OrderByDescending(sub => sub.SubmittedAt)
                    .Select(sub => new StudentSubmissionDto
                    {
                        SubmissionId = sub.IdSubmission,
                        AssignmentId = sub.IdAssignmentNavigation.IdAssignment,
                        AssignmentTitle = sub.IdAssignmentNavigation.Title,
                        CourseCode = sub.IdAssignmentNavigation.IdCourseNavigation.Code,
                        RepositoryUrl = sub.RepositoryUrl,
                        Status = sub.Status,
                        Score = sub.Score
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (dashboard is null)
        {
            return NotFound(new { message = "Student was not found." });
        }

        return Ok(dashboard);
    }
}
