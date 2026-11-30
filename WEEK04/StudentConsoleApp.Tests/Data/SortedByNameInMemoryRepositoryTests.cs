using StudentConsoleApp.Data;
using StudentConsoleApp.Models;

namespace StudentConsoleApp.Tests.Data;

public class SortedByNameInMemoryRepositoryTests
{
    [Fact]
    public void GetAll_ReturnsEntitiesOrderedByName()
    {
        var repository = new SortedByNameInMemoryRepository<Student>();
        repository.Add(new Student { Name = "Chen Wu", Age = 15, RollNumber = "R-003", Email = "c@example.com" });
        repository.Add(new Student { Name = "Asha Rao", Age = 16, RollNumber = "R-001", Email = "a@example.com" });
        repository.Add(new Student { Name = "Ben Fernandes", Age = 17, RollNumber = "R-002", Email = "b@example.com" });

        var names = repository.GetAll().Select(s => s.Name).ToList();

        Assert.Equal(new[] { "Asha Rao", "Ben Fernandes", "Chen Wu" }, names);
    }
}
