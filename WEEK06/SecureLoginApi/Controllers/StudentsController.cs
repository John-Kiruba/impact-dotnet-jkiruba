using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureLoginApi.Dtos;
using SecureLoginApi.Models;
using SecureLoginApi.Services;

namespace SecureLoginApi.Controllers;

// [Authorize] on the class: every action needs a valid token (else 401).
// The write action adds a ROLE requirement, so a valid Student token is
// authenticated but not authorized -> 403. The check runs on the server
// for every request; hiding a button in a UI would protect nothing.
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class StudentsController : ControllerBase
{
    private readonly IStudentRecordStore _store;

    public StudentsController(IStudentRecordStore store)
    {
        _store = store;
    }

    /// <summary>Any signed-in user (Student or Teacher) can read scores.</summary>
    /// <response code="200">All student records.</response>
    /// <response code="401">No token, or an invalid one.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IEnumerable<StudentRecord>> GetAll() => Ok(_store.GetAll());

    /// <summary>Teacher-only write: sets a student's score.</summary>
    /// <response code="200">The updated record.</response>
    /// <response code="400">Score outside 0-100.</response>
    /// <response code="401">No token, or an invalid one.</response>
    /// <response code="403">Signed in, but not a Teacher.</response>
    /// <response code="404">No student with that id.</response>
    [HttpPut("{id:int}/score")]
    [Authorize(Roles = Roles.Teacher)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<StudentRecord> UpdateScore(int id, ScoreUpdateDto dto)
    {
        var updated = _store.UpdateScore(id, dto.Score);
        return updated is null ? NotFound() : Ok(updated);
    }
}
