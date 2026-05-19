using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Models;

namespace UniversityTasksDbFirstApi.Services;

public class SubmissionService
{
    private readonly UniversityTasksDbContext _context;

    public SubmissionService(UniversityTasksDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<SubmissionDto>> CreateSubmissionAsync(CreateSubmissionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.RepositoryUrl))
        {
            return ServiceResult<SubmissionDto>.BadRequest("Repository URL cannot be blank.");
        }

        if (!dto.RepositoryUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            return ServiceResult<SubmissionDto>.BadRequest("Repository URL must start with https://.");
        }

        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.IdStudent == dto.StudentId);

        if (student is null)
        {
            return ServiceResult<SubmissionDto>.NotFound("Student was not found.");
        }

        if (!student.IsActive)
        {
            return ServiceResult<SubmissionDto>.BadRequest("Student is not active.");
        }

        var assignment = await _context.Assignments
            .Include(a => a.IdCourseNavigation)
            .FirstOrDefaultAsync(a => a.IdAssignment == dto.AssignmentId);

        if (assignment is null)
        {
            return ServiceResult<SubmissionDto>.NotFound("Assignment was not found.");
        }

        if (!assignment.IsPublished)
        {
            return ServiceResult<SubmissionDto>.BadRequest("Assignment is not published.");
        }

        var isEnrolled = await _context.Enrollments.AnyAsync(e =>
            e.IdStudent == dto.StudentId &&
            e.IdCourse == assignment.IdCourse &&
            (e.Status == "Active" || e.Status == "Completed"));

        if (!isEnrolled)
        {
            return ServiceResult<SubmissionDto>.BadRequest("Student is not actively enrolled in this assignment's course.");
        }

        var alreadySubmitted = await _context.Submissions.AnyAsync(s =>
            s.IdStudent == dto.StudentId &&
            s.IdAssignment == dto.AssignmentId);

        if (alreadySubmitted)
        {
            return ServiceResult<SubmissionDto>.Conflict("Student has already submitted this assignment.");
        }

        var now = DateTime.UtcNow;
        var submission = new Submission
        {
            IdStudent = dto.StudentId,
            IdAssignment = dto.AssignmentId,
            RepositoryUrl = dto.RepositoryUrl.Trim(),
            SubmittedAt = now,
            Status = assignment.DueDate < now ? "Late" : "Submitted"
        };

        _context.Submissions.Add(submission);
        await _context.SaveChangesAsync();

        return ServiceResult<SubmissionDto>.Created(await GetSubmissionDtoAsync(submission.IdSubmission));
    }

    public async Task<ServiceResult<SubmissionDto>> GradeSubmissionAsync(int idSubmission, GradeSubmissionDto dto)
    {
        var submission = await _context.Submissions
            .Include(s => s.IdAssignmentNavigation)
            .Include(s => s.IdStudentNavigation)
            .FirstOrDefaultAsync(s => s.IdSubmission == idSubmission);

        if (submission is null)
        {
            return ServiceResult<SubmissionDto>.NotFound("Submission was not found.");
        }

        if (dto.Score < 0)
        {
            return ServiceResult<SubmissionDto>.BadRequest("Score cannot be lower than 0.");
        }

        if (dto.Score > submission.IdAssignmentNavigation.MaxPoints)
        {
            return ServiceResult<SubmissionDto>.BadRequest("Score cannot be higher than assignment max points.");
        }

        submission.Score = dto.Score;
        submission.Feedback = dto.Feedback;
        submission.Status = "Graded";

        await _context.SaveChangesAsync();

        return ServiceResult<SubmissionDto>.Ok(ToSubmissionDto(submission));
    }

    public async Task<ServiceResult<object>> DeleteSubmissionAsync(int idSubmission)
    {
        var submission = await _context.Submissions
            .FirstOrDefaultAsync(s => s.IdSubmission == idSubmission);

        if (submission is null)
        {
            return ServiceResult<object>.NotFound("Submission was not found.");
        }

        if (submission.Status == "Graded")
        {
            return ServiceResult<object>.BadRequest("A graded submission cannot be deleted.");
        }

        _context.Submissions.Remove(submission);
        await _context.SaveChangesAsync();

        return ServiceResult<object>.NoContent();
    }

    public async Task<SubmissionDto?> GetSubmissionDtoAsync(int idSubmission)
    {
        return await _context.Submissions
            .AsNoTracking()
            .Where(s => s.IdSubmission == idSubmission)
            .Select(s => new SubmissionDto
            {
                SubmissionId = s.IdSubmission,
                RepositoryUrl = s.RepositoryUrl,
                Status = s.Status,
                Score = s.Score,
                Feedback = s.Feedback,
                Student = new StudentShortDto
                {
                    StudentId = s.IdStudentNavigation.IdStudent,
                    IndexNumber = s.IdStudentNavigation.IndexNumber,
                    FullName = s.IdStudentNavigation.FirstName + " " + s.IdStudentNavigation.LastName
                },
                Assignment = new AssignmentShortDto
                {
                    AssignmentId = s.IdAssignmentNavigation.IdAssignment,
                    Title = s.IdAssignmentNavigation.Title,
                    MaxPoints = s.IdAssignmentNavigation.MaxPoints
                }
            })
            .FirstOrDefaultAsync();
    }

    private static SubmissionDto ToSubmissionDto(Submission submission)
    {
        return new SubmissionDto
        {
            SubmissionId = submission.IdSubmission,
            RepositoryUrl = submission.RepositoryUrl,
            Status = submission.Status,
            Score = submission.Score,
            Feedback = submission.Feedback,
            Student = new StudentShortDto
            {
                StudentId = submission.IdStudentNavigation.IdStudent,
                IndexNumber = submission.IdStudentNavigation.IndexNumber,
                FullName = $"{submission.IdStudentNavigation.FirstName} {submission.IdStudentNavigation.LastName}"
            },
            Assignment = new AssignmentShortDto
            {
                AssignmentId = submission.IdAssignmentNavigation.IdAssignment,
                Title = submission.IdAssignmentNavigation.Title,
                MaxPoints = submission.IdAssignmentNavigation.MaxPoints
            }
        };
    }
}

public class ServiceResult<T>
{
    private ServiceResult(int statusCode, string? message, T? value)
    {
        StatusCode = statusCode;
        Message = message;
        Value = value;
    }

    public int StatusCode { get; }

    public string? Message { get; }

    public T? Value { get; }

    public static ServiceResult<T> Ok(T value) => new(StatusCodes.Status200OK, null, value);

    public static ServiceResult<T> Created(T? value) => new(StatusCodes.Status201Created, null, value);

    public static ServiceResult<T> NoContent() => new(StatusCodes.Status204NoContent, null, default);

    public static ServiceResult<T> BadRequest(string message) => new(StatusCodes.Status400BadRequest, message, default);

    public static ServiceResult<T> NotFound(string message) => new(StatusCodes.Status404NotFound, message, default);

    public static ServiceResult<T> Conflict(string message) => new(StatusCodes.Status409Conflict, message, default);
}
