using Microsoft.AspNetCore.Mvc;
using StudentApi.Dtos;
using StudentApi.Services;

namespace StudentApi.Controllers;

// Thin, mirroring StudentsController: no business logic, DTOs in/out,
// correct status codes.
[ApiController]
[Route("api/[controller]")]
public class TeachersController : ControllerBase
{
    private readonly ITeacherService _service;

    public TeachersController(ITeacherService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<IEnumerable<TeacherReadDto>> GetAll() =>
        Ok(_service.GetAll().Select(t => t.ToReadDto()));

    [HttpGet("{id:int}")]
    public ActionResult<TeacherReadDto> GetById(int id)
    {
        var teacher = _service.GetById(id);
        return teacher is null ? NotFound() : Ok(teacher.ToReadDto());
    }

    [HttpPost]
    public ActionResult<TeacherReadDto> Create(TeacherCreateDto dto)
    {
        var result = _service.AddTeacher(dto.ToEntity());
        if (!result.Success)
            return BadRequest(result.Error);

        var readDto = result.Data!.ToReadDto();
        return CreatedAtAction(nameof(GetById), new { id = readDto.Id }, readDto);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, TeacherCreateDto dto)
    {
        var teacher = dto.ToEntity();
        teacher.Id = id;
        var result = _service.UpdateTeacher(teacher);
        if (!result.Success)
            return result.Error!.Contains("does not exist") ? NotFound(result.Error) : BadRequest(result.Error);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var result = _service.DeleteTeacher(id);
        return result.Success ? NoContent() : NotFound(result.Error);
    }
}
