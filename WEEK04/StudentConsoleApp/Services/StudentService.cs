using StudentConsoleApp.Data;
using StudentConsoleApp.Models;

namespace StudentConsoleApp.Services;

// All business rules live here: no duplicate roll numbers, no empty
// names, no invalid ages. The view and controller never see these checks.
public class StudentService : IStudentService
{
    private readonly IRepository<Student> _repository;
    private readonly TransactionLog _transactionLog;

    public StudentService(IRepository<Student> repository, TransactionLog transactionLog)
    {
        _repository = repository;
        _transactionLog = transactionLog;
    }

    public ServiceResult<Student> AddStudent(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.Name))
            return ServiceResult<Student>.Fail("Name cannot be empty.");

        // Student.Age already rejects this at construction time; this is a
        // defence-in-depth check so the rule still holds if an entity ever
        // arrives from somewhere that bypasses the property setter.
        if (student.Age < 5 || student.Age > 100)
            return ServiceResult<Student>.Fail("Age must be between 5 and 100.");

        if (_repository.GetAll().Any(s => s.RollNumber == student.RollNumber))
            return ServiceResult<Student>.Fail($"Roll number '{student.RollNumber}' is already in use.");

        _repository.Add(student);
        _transactionLog.LogMutation("Add", student.ToString());
        return ServiceResult<Student>.Ok(student);
    }

    public IEnumerable<Student> GetAll() => _repository.GetAll();

    public Student? GetById(int id) => _repository.GetById(id);

    public ServiceResult UpdateStudent(Student student)
    {
        if (_repository.GetById(student.Id) is null)
            return ServiceResult.Fail($"Student {student.Id} does not exist.");

        if (string.IsNullOrWhiteSpace(student.Name))
            return ServiceResult.Fail("Name cannot be empty.");

        if (student.Age < 5 || student.Age > 100)
            return ServiceResult.Fail("Age must be between 5 and 100.");

        if (_repository.GetAll().Any(s => s.RollNumber == student.RollNumber && s.Id != student.Id))
            return ServiceResult.Fail($"Roll number '{student.RollNumber}' is already in use.");

        _repository.Update(student);
        _transactionLog.LogMutation("Update", student.ToString());
        return ServiceResult.Ok();
    }

    public ServiceResult DeleteStudent(int id)
    {
        var existing = _repository.GetById(id);
        if (existing is null)
            return ServiceResult.Fail($"Student {id} does not exist.");

        _repository.Delete(id);
        _transactionLog.LogMutation("Delete", existing.ToString());
        return ServiceResult.Ok();
    }
}
