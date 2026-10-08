using StudentConsoleApp.Models;

namespace StudentConsoleApp.Services;

public interface IStudentService
{
    ServiceResult<Student> AddStudent(Student student);
    IEnumerable<Student> GetAll();
    Student? GetById(int id);
    ServiceResult UpdateStudent(Student student);
    ServiceResult DeleteStudent(int id);
}
