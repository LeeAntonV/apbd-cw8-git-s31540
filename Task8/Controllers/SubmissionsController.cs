using Microsoft.AspNetCore.Mvc;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Services;

namespace UniversityTasksDbFirstApi.Controllers;

[ApiController]
[Route("api/submissions")]
public class SubmissionsController : ControllerBase
{
    private readonly SubmissionService _submissionService;

    public SubmissionsController(SubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    [HttpGet("{idSubmission:int}")]
    public async Task<ActionResult<SubmissionDto>> GetSubmission(int idSubmission)
    {
        var submission = await _submissionService.GetSubmissionDtoAsync(idSubmission);

        if (submission is null)
        {
            return NotFound(new { message = "Submission was not found." });
        }

        return Ok(submission);
    }

    [HttpPost]
    public async Task<ActionResult<SubmissionDto>> CreateSubmission(CreateSubmissionDto dto)
    {
        var result = await _submissionService.CreateSubmissionAsync(dto);

        return result.StatusCode switch
        {
            StatusCodes.Status201Created => CreatedAtAction(
                nameof(GetSubmission),
                new { idSubmission = result.Value!.SubmissionId },
                result.Value),
            StatusCodes.Status400BadRequest => BadRequest(new { message = result.Message }),
            StatusCodes.Status404NotFound => NotFound(new { message = result.Message }),
            StatusCodes.Status409Conflict => Conflict(new { message = result.Message }),
            _ => StatusCode(result.StatusCode, new { message = result.Message })
        };
    }

    [HttpPut("{idSubmission:int}/grade")]
    public async Task<ActionResult<SubmissionDto>> GradeSubmission(int idSubmission, GradeSubmissionDto dto)
    {
        var result = await _submissionService.GradeSubmissionAsync(idSubmission, dto);

        return result.StatusCode switch
        {
            StatusCodes.Status200OK => Ok(result.Value),
            StatusCodes.Status400BadRequest => BadRequest(new { message = result.Message }),
            StatusCodes.Status404NotFound => NotFound(new { message = result.Message }),
            _ => StatusCode(result.StatusCode, new { message = result.Message })
        };
    }

    [HttpDelete("{idSubmission:int}")]
    public async Task<IActionResult> DeleteSubmission(int idSubmission)
    {
        var result = await _submissionService.DeleteSubmissionAsync(idSubmission);

        return result.StatusCode switch
        {
            StatusCodes.Status204NoContent => NoContent(),
            StatusCodes.Status400BadRequest => BadRequest(new { message = result.Message }),
            StatusCodes.Status404NotFound => NotFound(new { message = result.Message }),
            _ => StatusCode(result.StatusCode, new { message = result.Message })
        };
    }
}
