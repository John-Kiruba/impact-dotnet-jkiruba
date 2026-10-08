using StudentConsoleApp.Data;
using StudentConsoleApp.Models;

// Day 1 scratch check: exercise all five repository operations directly.
// The service/view/controller layers arrive on Day 2 and Day 3.
var repository = new InMemoryRepository<Student>();

repository.Add(new Student { Name = "Asha Rao", Age = 16, RollNumber = "R-001", Email = "asha@example.com" });
repository.Add(new Student { Name = "Ben Fernandes", Age = 17, RollNumber = "R-002", Email = "ben@example.com" });
repository.Add(new Student { Name = "Chen Wu", Age = 15, RollNumber = "R-003", Email = "chen@example.com" });

Console.WriteLine("-- GetAll --");
foreach (var student in repository.GetAll())
    Console.WriteLine(student);

Console.WriteLine("\n-- GetById(2) --");
Console.WriteLine(repository.GetById(2));

var toUpdate = repository.GetById(2)!;
toUpdate.Email = "ben.fernandes@example.com";
repository.Update(toUpdate);
Console.WriteLine("\n-- After Update(2) --");
Console.WriteLine(repository.GetById(2));

repository.Delete(3);
Console.WriteLine("\n-- After Delete(3) --");
foreach (var student in repository.GetAll())
    Console.WriteLine(student);
