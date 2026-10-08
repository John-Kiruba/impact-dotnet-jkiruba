using Microsoft.AspNetCore.Mvc;

namespace StudentApi.Controllers;

// Day 1: routing only - a hard-coded list proves the routes work before
// the real service/repository are wired in on Day 2.
[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private static readonly List<string> HardCodedStudents = new()
    {
        "Asha Rao",
        "Ben Fernandes",
        "Chen Wu",
    };

    [HttpGet]
    public ActionResult<IEnumerable<string>> GetAll() => Ok(HardCodedStudents);

    [HttpGet("{id}")]
    public ActionResult<string> GetById(int id)
    {
        if (id < 0 || id >= HardCodedStudents.Count)
            return NotFound();

        return Ok(HardCodedStudents[id]);
    }
}
