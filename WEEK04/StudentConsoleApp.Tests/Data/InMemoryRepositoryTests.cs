using StudentConsoleApp.Data;
using StudentConsoleApp.Models;

namespace StudentConsoleApp.Tests.Data;

// Task 4.2: all five repository operations, replacing the throwaway Main()
// check with something that keeps running on every build.
public class InMemoryRepositoryTests
{
    private static Student MakeStudent(string name, string roll) =>
        new() { Name = name, Age = 16, RollNumber = roll, Email = $"{roll}@example.com" };

    [Fact]
    public void AllFiveOperations_Work()
    {
        var repository = new InMemoryRepository<Student>();

        // Add (x3 seed) - ids are assigned sequentially.
        repository.Add(MakeStudent("Asha Rao", "R-001"));
        repository.Add(MakeStudent("Ben Fernandes", "R-002"));
        repository.Add(MakeStudent("Chen Wu", "R-003"));

        // GetAll
        Assert.Equal(new[] { 1, 2, 3 }, repository.GetAll().Select(s => s.Id));

        // GetById
        Assert.Equal("Ben Fernandes", repository.GetById(2)!.Name);
        Assert.Null(repository.GetById(99));

        // Update
        var updated = MakeStudent("Ben F.", "R-002");
        updated.Id = 2;
        repository.Update(updated);
        Assert.Equal("Ben F.", repository.GetById(2)!.Name);

        // Delete
        repository.Delete(1);
        Assert.Null(repository.GetById(1));
        Assert.Equal(2, repository.GetAll().Count());
    }

    [Fact]
    public void Update_MissingId_Throws()
    {
        var repository = new InMemoryRepository<Student>();
        var ghost = MakeStudent("Ghost", "R-404");
        ghost.Id = 404;

        Assert.Throws<KeyNotFoundException>(() => repository.Update(ghost));
    }
}
