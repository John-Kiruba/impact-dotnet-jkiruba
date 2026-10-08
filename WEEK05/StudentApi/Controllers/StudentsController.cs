using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;
using StudentApi.Services;

namespace StudentApi.Controllers;

// No business logic here - every action only calls the service and maps
// its result onto an HTTP response.
[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;

    public StudentsController(IStudentService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Student>> GetAll() => Ok(_service.GetAll());

    [HttpGet("{id}")]
    public ActionResult<Student> GetById(int id)
    {
        var student = _service.GetById(id);
        return student is null ? NotFound() : Ok(student);
    }

    [HttpPost]
    public ActionResult<Student> Create(Student student)
    {
        var result = _service.AddStudent(student);
        if (!result.Success)
            return BadRequest(result.Error);

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Student student)
    {
        student.Id = id;
        var result = _service.UpdateStudent(student);
        if (!result.Success)
            return result.Error!.Contains("does not exist") ? NotFound(result.Error) : BadRequest(result.Error);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var result = _service.DeleteStudent(id);
        return result.Success ? NoContent() : NotFound(result.Error);
    }
}
