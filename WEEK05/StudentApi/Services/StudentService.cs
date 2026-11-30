using StudentApi.Data;
using StudentApi.Models;

namespace StudentApi.Services;

// All business rules live here, behind the Repository pattern: the
// controller calls this and only this. These are the Week-4 rules carried
// over unchanged (non-empty name, age 5-100, unique roll number). The data
// annotations reject bad HTTP bodies first, but the service still enforces
// the rules itself so they hold for any caller, not just the controller.
public class StudentService : IStudentService
{
    private readonly IRepository<Student> _repository;

    public StudentService(IRepository<Student> repository)
    {
        _repository = repository;
    }

    public ServiceResult<Student> AddStudent(Student student)
    {
        var error = Validate(student);
        if (error is not null)
            return ServiceResult<Student>.Fail(error);

        if (_repository.GetAll().Any(s => s.RollNumber == student.RollNumber))
            return ServiceResult<Student>.Fail($"Roll number '{student.RollNumber}' is already in use.");

        _repository.Add(student);
        return ServiceResult<Student>.Ok(student);
    }

    public IEnumerable<Student> GetAll() => _repository.GetAll();

    public Student? GetById(int id) => _repository.GetById(id);

    public ServiceResult UpdateStudent(Student student)
    {
        var existing = _repository.GetById(student.Id);
        if (existing is null)
            return ServiceResult.NotFound($"Student {student.Id} does not exist.");

        var error = Validate(student);
        if (error is not null)
            return ServiceResult.Fail(error);

        if (_repository.GetAll().Any(s => s.RollNumber == student.RollNumber && s.Id != student.Id))
            return ServiceResult.Fail($"Roll number '{student.RollNumber}' is already in use.");

        // The update DTO carries no internal fields, so keep the stored
        // value rather than wiping it.
        student.InternalAdmissionNotes = existing.InternalAdmissionNotes;
        _repository.Update(student);
        return ServiceResult.Ok();
    }

    public ServiceResult DeleteStudent(int id)
    {
        if (_repository.GetById(id) is null)
            return ServiceResult.NotFound($"Student {id} does not exist.");

        _repository.Delete(id);
        return ServiceResult.Ok();
    }

    // Case-insensitive LINQ filter; an empty/whitespace query returns all.
    public IEnumerable<Student> Search(string? name) =>
        string.IsNullOrWhiteSpace(name)
            ? _repository.GetAll()
            : _repository.GetAll().Where(s => s.Name.Contains(name.Trim(), StringComparison.OrdinalIgnoreCase));

    private static string? Validate(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.Name))
            return "Name cannot be empty.";
        if (student.Age < 5 || student.Age > 100)
            return "Age must be between 5 and 100.";
        return null;
    }
}
