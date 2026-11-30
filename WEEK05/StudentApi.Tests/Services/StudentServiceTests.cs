using Moq;
using StudentApi.Data;
using StudentApi.Models;
using StudentApi.Services;

namespace StudentApi.Tests.Services;

public class StudentServiceTests
{
    private static Student MakeStudent(int id = 0, string roll = "R-001", string name = "Asha Rao") =>
        new() { Id = id, Name = name, Age = 16, RollNumber = roll, Email = "asha@example.com" };

    [Fact]
    public void AddStudent_ValidStudent_Succeeds()
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetAll()).Returns(Enumerable.Empty<Student>());
        var service = new StudentService(repository.Object);

        var result = service.AddStudent(MakeStudent());

        Assert.True(result.Success);
        repository.Verify(r => r.Add(It.IsAny<Student>()), Times.Once);
    }

    [Fact]
    public void AddStudent_DuplicateRollNumber_IsRejected()
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetAll()).Returns(new[] { MakeStudent(id: 1, roll: "R-001") });
        var service = new StudentService(repository.Object);

        var result = service.AddStudent(MakeStudent(roll: "R-001"));

        Assert.False(result.Success);
        repository.Verify(r => r.Add(It.IsAny<Student>()), Times.Never);
    }

    [Theory]
    [InlineData("", 16)]
    [InlineData("   ", 16)]
    [InlineData("Asha", 4)]
    [InlineData("Asha", 101)]
    public void AddStudent_InvalidNameOrAge_IsRejected(string name, int age)
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetAll()).Returns(Enumerable.Empty<Student>());
        var service = new StudentService(repository.Object);

        var result = service.AddStudent(new Student { Name = name, Age = age, RollNumber = "R-001" });

        Assert.False(result.Success);
        repository.Verify(r => r.Add(It.IsAny<Student>()), Times.Never);
    }

    [Fact]
    public void UpdateStudent_Valid_SucceedsAndKeepsInternalNotes()
    {
        var existing = MakeStudent(id: 1);
        existing.InternalAdmissionNotes = "scholarship";
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetById(1)).Returns(existing);
        repository.Setup(r => r.GetAll()).Returns(new[] { existing });
        var service = new StudentService(repository.Object);

        var incoming = MakeStudent(id: 1, name: "Asha R.");
        var result = service.UpdateStudent(incoming);

        Assert.True(result.Success);
        Assert.Equal("scholarship", incoming.InternalAdmissionNotes);
        repository.Verify(r => r.Update(incoming), Times.Once);
    }

    [Fact]
    public void UpdateStudent_DuplicateRoll_IsRejectedAsBadRequestNotNotFound()
    {
        var first = MakeStudent(id: 1, roll: "R-001");
        var second = MakeStudent(id: 2, roll: "R-002");
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetById(1)).Returns(first);
        repository.Setup(r => r.GetAll()).Returns(new[] { first, second });
        var service = new StudentService(repository.Object);

        var result = service.UpdateStudent(MakeStudent(id: 1, roll: "R-002"));

        Assert.False(result.Success);
        Assert.False(result.IsNotFound);
    }

    [Fact]
    public void UpdateStudent_EmptyName_IsRejected()
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetById(1)).Returns(MakeStudent(id: 1));
        var service = new StudentService(repository.Object);

        var result = service.UpdateStudent(MakeStudent(id: 1, name: ""));

        Assert.False(result.Success);
        Assert.False(result.IsNotFound);
    }

    [Fact]
    public void UpdateStudent_MissingId_IsFlaggedNotFound()
    {
        var repository = new Mock<IRepository<Student>>();
        var service = new StudentService(repository.Object);

        Assert.True(service.UpdateStudent(MakeStudent(id: 42)).IsNotFound);
        Assert.True(service.DeleteStudent(42).IsNotFound);
    }

    [Fact]
    public void UpdateStudent_MissingId_FailsCleanly()
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetById(99)).Returns((Student?)null);
        var service = new StudentService(repository.Object);

        var result = service.UpdateStudent(MakeStudent(id: 99));

        Assert.False(result.Success);
        repository.Verify(r => r.Update(It.IsAny<Student>()), Times.Never);
    }

    [Fact]
    public void DeleteStudent_MissingId_FailsCleanly()
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetById(99)).Returns((Student?)null);
        var service = new StudentService(repository.Object);

        var result = service.DeleteStudent(99);

        Assert.False(result.Success);
        repository.Verify(r => r.Delete(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void DeleteStudent_ExistingId_Succeeds()
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetById(1)).Returns(MakeStudent(id: 1));
        var service = new StudentService(repository.Object);

        var result = service.DeleteStudent(1);

        Assert.True(result.Success);
        repository.Verify(r => r.Delete(1), Times.Once);
    }

    [Fact]
    public void Search_MatchingName_ReturnsHit()
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetAll()).Returns(new[] { MakeStudent(id: 1, name: "Asha Rao") });
        var service = new StudentService(repository.Object);

        var results = service.Search("asha");

        Assert.Single(results);
    }

    [Fact]
    public void Search_NoMatch_ReturnsEmpty()
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetAll()).Returns(new[] { MakeStudent(id: 1, name: "Asha Rao") });
        var service = new StudentService(repository.Object);

        var results = service.Search("zzz");

        Assert.Empty(results);
    }

    [Fact]
    public void Search_EmptyQuery_ReturnsAll()
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetAll()).Returns(new[]
        {
            MakeStudent(id: 1, name: "Asha Rao"),
            MakeStudent(id: 2, roll: "R-002", name: "Ben Fernandes"),
        });
        var service = new StudentService(repository.Object);

        var results = service.Search(null);

        Assert.Equal(2, results.Count());
    }
}
