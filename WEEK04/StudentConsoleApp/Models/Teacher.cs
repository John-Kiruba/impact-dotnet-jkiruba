namespace StudentConsoleApp.Models;

// Data only: no console I/O, no list/repository code, no menu logic.
public class Teacher : IEntity, INamed
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;

    public override string ToString() => $"[{Id}] {Name} ({Designation}, {Email})";
}
