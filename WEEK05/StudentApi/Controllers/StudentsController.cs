using Microsoft.AspNetCore.Mvc;
using StudentApi.Dtos;
using StudentApi.Services;
using StudentApi.Services.Grading;

namespace StudentApi.Controllers;

// No business logic here - every action only calls the service and maps
// DTOs <-> entities and the result onto an HTTP response.
[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;
    private readonly ILogger<StudentsController> _logger;

    public StudentsController(IStudentService service, ILogger<StudentsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<IEnumerable<StudentReadDto>> GetAll() =>
        Ok(_service.GetAll().Select(s => s.ToReadDto()));

    [HttpGet("search")]
    public ActionResult<IEnumerable<StudentReadDto>> Search([FromQuery] string? name) =>
        Ok(_service.Search(name).Select(s => s.ToReadDto()));

    [HttpGet("{id:int}")]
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

    [HttpPost]
    public ActionResult<StudentReadDto> Create(StudentCreateDto dto)
    {
        var result = _service.AddStudent(dto.ToEntity());
        if (!result.Success)
            return BadRequest(result.Error);

        _logger.LogInformation("Created student {StudentId}", result.Data!.Id);
        var readDto = result.Data.ToReadDto();
        return CreatedAtAction(nameof(GetById), new { id = readDto.Id }, readDto);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, StudentCreateDto dto)
    {
        var student = dto.ToEntity();
        student.Id = id;
        var result = _service.UpdateStudent(student);
        if (!result.Success)
            return result.Error!.Contains("does not exist") ? NotFound(result.Error) : BadRequest(result.Error);

        return NoContent();
    }

    [HttpGet("{id:int}/grade")]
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

    [HttpDelete("{id:int}")]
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
