using Moq;
using StudentConsoleApp.Data;
using StudentConsoleApp.Models;
using StudentConsoleApp.Services;

namespace StudentConsoleApp.Tests.Services;

public class StudentServiceTests
{
    private static Student MakeStudent(int id = 0, string roll = "R-001", string name = "Asha Rao", int age = 16) =>
        new() { Id = id, Name = name, RollNumber = roll, Age = age, Email = "asha@example.com" };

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
        Assert.Contains("already in use", result.Error);
        repository.Verify(r => r.Add(It.IsAny<Student>()), Times.Never);
    }

    [Fact]
    public void AddStudent_EmptyName_IsRejected()
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetAll()).Returns(Enumerable.Empty<Student>());
        var service = new StudentService(repository.Object);

        var result = service.AddStudent(MakeStudent(name: " "));

        Assert.False(result.Success);
        repository.Verify(r => r.Add(It.IsAny<Student>()), Times.Never);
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
}
