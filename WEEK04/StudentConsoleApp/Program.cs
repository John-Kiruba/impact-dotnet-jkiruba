using StudentConsoleApp.Controllers;
using StudentConsoleApp.Data;
using StudentConsoleApp.Models;
using StudentConsoleApp.Services;
using StudentConsoleApp.Views;

// Day 3 scratch wiring - manual DI (with a one-line repo swap) arrives on
// Day 4, then the Microsoft DI container.
IRepository<Student> repository = new InMemoryRepository<Student>();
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
