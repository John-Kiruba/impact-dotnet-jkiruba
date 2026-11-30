using StudentConsoleApp.Data;
using StudentConsoleApp.Models;

namespace StudentConsoleApp.Services;

public class TeacherService : ITeacherService
{
    private readonly IRepository<Teacher> _repository;
    private readonly TransactionLog _transactionLog;

    public TeacherService(IRepository<Teacher> repository, TransactionLog transactionLog)
    {
        _repository = repository;
        _transactionLog = transactionLog;
    }

    public ServiceResult<Teacher> AddTeacher(Teacher teacher)
    {
        if (string.IsNullOrWhiteSpace(teacher.Name))
            return ServiceResult<Teacher>.Fail("Name cannot be empty.");

        if (string.IsNullOrWhiteSpace(teacher.Designation))
            return ServiceResult<Teacher>.Fail("Designation cannot be empty.");

        if (_repository.GetAll().Any(t => t.Email == teacher.Email))
            return ServiceResult<Teacher>.Fail($"Email '{teacher.Email}' is already in use.");

        _repository.Add(teacher);
        _transactionLog.LogMutation("Add", teacher.ToString());
        return ServiceResult<Teacher>.Ok(teacher);
    }

    public IEnumerable<Teacher> GetAll() => _repository.GetAll();

    public Teacher? GetById(int id) => _repository.GetById(id);

    public ServiceResult UpdateTeacher(Teacher teacher)
    {
        if (_repository.GetById(teacher.Id) is null)
            return ServiceResult.Fail($"Teacher {teacher.Id} does not exist.");

        if (string.IsNullOrWhiteSpace(teacher.Name))
            return ServiceResult.Fail("Name cannot be empty.");

        if (_repository.GetAll().Any(t => t.Email == teacher.Email && t.Id != teacher.Id))
            return ServiceResult.Fail($"Email '{teacher.Email}' is already in use.");

        _repository.Update(teacher);
        _transactionLog.LogMutation("Update", teacher.ToString());
        return ServiceResult.Ok();
    }

    public ServiceResult DeleteTeacher(int id)
    {
        var existing = _repository.GetById(id);
        if (existing is null)
            return ServiceResult.Fail($"Teacher {id} does not exist.");

        _repository.Delete(id);
        _transactionLog.LogMutation("Delete", existing.ToString());
        return ServiceResult.Ok();
    }
}
