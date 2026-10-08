using StudentApi.Data;
using StudentApi.Models;

namespace StudentApi.Services;

// All business rules live here, behind the Repository pattern: the
// controller calls this and only this.
public class StudentService : IStudentService
{
    private readonly IRepository<Student> _repository;

    public StudentService(IRepository<Student> repository)
    {
        _repository = repository;
    }

    public ServiceResult<Student> AddStudent(Student student)
    {
        if (_repository.GetAll().Any(s => s.RollNumber == student.RollNumber))
            return ServiceResult<Student>.Fail($"Roll number '{student.RollNumber}' is already in use.");

        _repository.Add(student);
        return ServiceResult<Student>.Ok(student);
    }

    public IEnumerable<Student> GetAll() => _repository.GetAll();

    public Student? GetById(int id) => _repository.GetById(id);

    public ServiceResult UpdateStudent(Student student)
    {
        if (_repository.GetById(student.Id) is null)
            return ServiceResult.Fail($"Student {student.Id} does not exist.");

        if (_repository.GetAll().Any(s => s.RollNumber == student.RollNumber && s.Id != student.Id))
            return ServiceResult.Fail($"Roll number '{student.RollNumber}' is already in use.");

        _repository.Update(student);
        return ServiceResult.Ok();
    }

    public ServiceResult DeleteStudent(int id)
    {
        if (_repository.GetById(id) is null)
            return ServiceResult.Fail($"Student {id} does not exist.");

        _repository.Delete(id);
        return ServiceResult.Ok();
    }

    public IEnumerable<Student> Search(string? name) =>
        string.IsNullOrWhiteSpace(name)
            ? _repository.GetAll()
            : _repository.GetAll().Where(s => s.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
}
