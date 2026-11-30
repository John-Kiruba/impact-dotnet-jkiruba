namespace StudentApi.Dtos;

// The shape callers get back: Id included, internal fields (e.g.
// Student.InternalAdmissionNotes) deliberately left out.
public class StudentReadDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public int Score { get; set; }
    public string RollNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
