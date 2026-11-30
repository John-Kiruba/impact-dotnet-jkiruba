using StudentApi.Models;

namespace StudentApi.Services;

public interface IStudentService
{
    ServiceResult<Student> AddStudent(Student student);
    IEnumerable<Student> GetAll();
    Student? GetById(int id);
    ServiceResult UpdateStudent(Student student);
    ServiceResult DeleteStudent(int id);
    IEnumerable<Student> Search(string? name);
}
