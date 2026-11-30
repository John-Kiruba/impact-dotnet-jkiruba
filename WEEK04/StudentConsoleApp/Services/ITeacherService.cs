using StudentConsoleApp.Models;

namespace StudentConsoleApp.Services;

public interface ITeacherService
{
    ServiceResult<Teacher> AddTeacher(Teacher teacher);
    IEnumerable<Teacher> GetAll();
    Teacher? GetById(int id);
    ServiceResult UpdateTeacher(Teacher teacher);
    ServiceResult DeleteTeacher(int id);
}
