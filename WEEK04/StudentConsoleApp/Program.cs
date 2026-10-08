using StudentConsoleApp.Controllers;
using StudentConsoleApp.Data;
using StudentConsoleApp.Models;
using StudentConsoleApp.Services;
using StudentConsoleApp.Views;

// Manual DI: new up repo -> service -> controller by hand and run the loop.
// To swap the repository implementation, change only this one line - the
// service, view and controller never need to know which one is in use:
IRepository<Student> repository = new InMemoryRepository<Student>();
// IRepository<Student> repository = new SortedByNameInMemoryRepository<Student>();

IStudentService service = new StudentService(repository);
var view = new StudentView();
var controller = new StudentController(service, view);

SeedData(repository);
controller.Run();

static void SeedData(IRepository<Student> repository)
{
    repository.Add(new Student { Name = "Asha Rao", Age = 16, RollNumber = "R-001", Email = "asha@example.com" });
    repository.Add(new Student { Name = "Ben Fernandes", Age = 17, RollNumber = "R-002", Email = "ben@example.com" });
    repository.Add(new Student { Name = "Chen Wu", Age = 15, RollNumber = "R-003", Email = "chen@example.com" });
}
