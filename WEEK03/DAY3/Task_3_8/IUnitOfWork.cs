namespace Task_3_8;

public interface IUnitOfWork
{
    IRepository<Student> Students { get; }
    IRepository<Course> Courses { get; }
    void Save();
}
