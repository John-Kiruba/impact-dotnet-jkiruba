using StudentApi.Data;
using StudentApi.Models;

namespace StudentApi.Services;

public class TeacherService : ITeacherService
{
    private readonly IRepository<Teacher> _repository;

    public TeacherService(IRepository<Teacher> repository)
    {
        _repository = repository;
    }

    public ServiceResult<Teacher> AddTeacher(Teacher teacher)
    {
        var error = Validate(teacher);
        if (error is not null)
            return ServiceResult<Teacher>.Fail(error);

        if (_repository.GetAll().Any(t => string.Equals(t.Email, teacher.Email, StringComparison.OrdinalIgnoreCase)))
            return ServiceResult<Teacher>.Fail($"Email '{teacher.Email}' is already in use.");

        _repository.Add(teacher);
        return ServiceResult<Teacher>.Ok(teacher);
    }

    public IEnumerable<Teacher> GetAll() => _repository.GetAll();

    public Teacher? GetById(int id) => _repository.GetById(id);

    public ServiceResult UpdateTeacher(Teacher teacher)
    {
        if (_repository.GetById(teacher.Id) is null)
            return ServiceResult.NotFound($"Teacher {teacher.Id} does not exist.");

        var error = Validate(teacher);
        if (error is not null)
            return ServiceResult.Fail(error);

        if (_repository.GetAll().Any(t => string.Equals(t.Email, teacher.Email, StringComparison.OrdinalIgnoreCase) && t.Id != teacher.Id))
            return ServiceResult.Fail($"Email '{teacher.Email}' is already in use.");

        _repository.Update(teacher);
        return ServiceResult.Ok();
    }

    public ServiceResult DeleteTeacher(int id)
    {
        if (_repository.GetById(id) is null)
            return ServiceResult.NotFound($"Teacher {id} does not exist.");

        _repository.Delete(id);
        return ServiceResult.Ok();
    }

    private static string? Validate(Teacher teacher)
    {
        if (string.IsNullOrWhiteSpace(teacher.Name))
            return "Name cannot be empty.";
        if (string.IsNullOrWhiteSpace(teacher.Designation))
            return "Designation cannot be empty.";
        return null;
    }
}
