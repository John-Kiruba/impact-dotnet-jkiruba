using Microsoft.AspNetCore.Mvc;
using StudentApi.Dtos;
using StudentApi.Services;
using StudentApi.Services.Grading;

namespace StudentApi.Controllers;

/// <summary>CRUD + search over students. No business logic here - every
/// action only calls the service and maps DTOs and results onto HTTP.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;
    private readonly ILogger<StudentsController> _logger;

    public StudentsController(IStudentService service, ILogger<StudentsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>Lists every student (200, possibly an empty list).</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<StudentReadDto>> GetAll() =>
        Ok(_service.GetAll().Select(s => s.ToReadDto()));

    /// <summary>Case-insensitive search by name.</summary>
    /// <param name="name">Part of a student's name, e.g. <c>asha</c>. Empty returns everyone.</param>
    /// <response code="200">The matching students, or an empty list when nothing matches.</response>
    [HttpGet("search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<StudentReadDto>> Search([FromQuery] string? name) =>
        Ok(_service.Search(name).Select(s => s.ToReadDto()));

    /// <summary>Gets one student by id.</summary>
    /// <response code="200">The student.</response>
    /// <response code="404">No student has that id.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<StudentReadDto> GetById(int id)
    {
        var student = _service.GetById(id);
        if (student is null)
        {
            _logger.LogWarning("Student {StudentId} not found", id);
            return NotFound();
        }

        return Ok(student.ToReadDto());
    }

    /// <summary>Creates a student.</summary>
    /// <response code="201">Created; the Location header points at the new student.</response>
    /// <response code="400">Invalid body or duplicate roll number.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<StudentReadDto> Create(StudentCreateDto dto)
    {
        var result = _service.AddStudent(dto.ToEntity());
        if (!result.Success)
            return BadRequest(result.Error);

        _logger.LogInformation("Created student {StudentId}", result.Data!.Id);
        var readDto = result.Data.ToReadDto();
        return CreatedAtAction(nameof(GetById), new { id = readDto.Id }, readDto);
    }

    /// <summary>Replaces a student.</summary>
    /// <response code="204">Updated.</response>
    /// <response code="400">Invalid body or duplicate roll number.</response>
    /// <response code="404">No student has that id.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Update(int id, StudentCreateDto dto)
    {
        var student = dto.ToEntity();
        student.Id = id;
        var result = _service.UpdateStudent(student);
        if (result.Success)
            return NoContent();

        if (result.IsNotFound)
        {
            _logger.LogWarning("Update failed, student {StudentId} not found", id);
            return NotFound(result.Error);
        }

        return BadRequest(result.Error);
    }

    /// <summary>Describes a student's score using the chosen grading strategy.</summary>
    /// <param name="id">Student id.</param>
    /// <param name="system"><c>Percentage</c> (default) or <c>Gpa</c> - picks the strategy at runtime.</param>
    /// <response code="200">The grade text.</response>
    /// <response code="404">No student has that id.</response>
    [HttpGet("{id:int}/grade")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<string> GetGrade(int id, [FromQuery] GradeSystem system = GradeSystem.Percentage)
    {
        var student = _service.GetById(id);
        if (student is null)
        {
            _logger.LogWarning("Student {StudentId} not found", id);
            return NotFound();
        }

        // The factory picks the strategy; this action never references
        // PercentageGradeStrategy or GpaGradeStrategy directly.
        var strategy = GradeStrategyFactory.Create(system);
        return Ok(strategy.Describe(student.Score));
    }

    /// <summary>Deletes a student.</summary>
    /// <response code="204">Deleted.</response>
    /// <response code="404">No student has that id.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        var result = _service.DeleteStudent(id);
        if (!result.Success)
        {
            _logger.LogWarning("Delete failed, student {StudentId} not found", id);
            return NotFound(result.Error);
        }

        return NoContent();
    }
}
