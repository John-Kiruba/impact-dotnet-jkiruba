using StudentConsoleApp.Data;
using StudentConsoleApp.Models;
using StudentConsoleApp.Services;

// Day 2 scratch check: exercise the service's business rules directly.
// The interactive view/controller loop arrives on Day 3.
IStudentService service = new StudentService(new InMemoryRepository<Student>());

var first = service.AddStudent(new Student { Name = "Asha Rao", Age = 16, RollNumber = "R-001", Email = "asha@example.com" });
Console.WriteLine($"Add Asha: success={first.Success}");

var duplicate = service.AddStudent(new Student { Name = "Imposter", Age = 20, RollNumber = "R-001", Email = "x@example.com" });
Console.WriteLine($"Add duplicate roll number: success={duplicate.Success}, error={duplicate.Error}");

var emptyName = service.AddStudent(new Student { Name = "", Age = 20, RollNumber = "R-002", Email = "y@example.com" });
Console.WriteLine($"Add empty name: success={emptyName.Success}, error={emptyName.Error}");

Console.WriteLine("\n-- All students --");
foreach (var s in service.GetAll())
    Console.WriteLine(s);
