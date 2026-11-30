using System.ComponentModel.DataAnnotations;

namespace StudentApi.Models;

// Data only - [ApiController] (on StudentsController) turns a failed
// annotation into an automatic 400 response during model binding, before
// the action method ever runs. No manual "if invalid" check is written
// for these rules; removing [ApiController] would stop that automatic
// behaviour and the action would run with an invalid model instead.
public class Student : IEntity
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Range(5, 100)]
    public int Age { get; set; }

    [Range(0, 100)]
    public int Score { get; set; }

    [Required]
    public string RollNumber { get; set; } = string.Empty;

    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    // Internal-only: never mapped onto StudentReadDto, so it can never
    // appear in an API response regardless of what the entity holds.
    public string InternalAdmissionNotes { get; set; } = string.Empty;
}
