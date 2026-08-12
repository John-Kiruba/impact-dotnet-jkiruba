namespace Task_3_8;

// In a real DB-backed implementation, Save() would wrap a DbContext.SaveChanges()
// call (or an explicit transaction commit). Here it simulates committing the
// in-memory changes made through the exposed repositories as a single unit.
public class UnitOfWork : IUnitOfWork
{
    public IRepository<Student> Students { get; }
    public IRepository<Course> Courses { get; }

    public UnitOfWork()
    {
        Students = new StudentRepository();
        Courses = new CourseRepository();
    }

    public void Save()
    {
        Console.WriteLine("[UnitOfWork] Changes committed.");
    }
}
