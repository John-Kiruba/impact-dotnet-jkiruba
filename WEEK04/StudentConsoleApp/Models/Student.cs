namespace StudentConsoleApp.Models;

// Data only: no console I/O, no list/repository code, no menu logic.
public class Student : IEntity, INamed
{
    private int _age;

    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RollNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public int Age
    {
        get => _age;
        set
        {
            if (value < 5 || value > 100)
                throw new ArgumentOutOfRangeException(nameof(value), "Student age must be between 5 and 100.");
            _age = value;
        }
    }

    public override string ToString() => $"[{Id}] {Name} (Roll {RollNumber}, Age {Age}, {Email})";
}
