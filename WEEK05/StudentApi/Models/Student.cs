namespace StudentApi.Models;

// Data only - validation attributes arrive on Day 3 once the API needs to
// turn them into automatic 400 responses via model binding.
public class Student : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public string RollNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
