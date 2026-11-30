using System.ComponentModel.DataAnnotations;

namespace StudentApi.Dtos;

// The shape callers may send in: no Id (the server assigns it) and no
// internal fields.
public class StudentCreateDto
{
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
}
