using System.ComponentModel.DataAnnotations;

namespace StudentApi.Models;

public class Teacher : IEntity
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Designation { get; set; } = string.Empty;
}
