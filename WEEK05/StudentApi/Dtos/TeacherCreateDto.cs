using System.ComponentModel.DataAnnotations;

namespace StudentApi.Dtos;

public class TeacherCreateDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Designation { get; set; } = string.Empty;
}
