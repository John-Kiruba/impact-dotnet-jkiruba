using Moq;
using StudentConsoleApp.Data;
using StudentConsoleApp.Models;
using StudentConsoleApp.Services;

namespace StudentConsoleApp.Tests.Services;

public class TeacherServiceTests
{
    private readonly TransactionLog _transactionLog = new();

    private static Teacher MakeTeacher(int id = 0, string email = "meera@example.com", string name = "Dr. Meera Nair", string designation = "Lecturer") =>
        new() { Id = id, Name = name, Email = email, Designation = designation };

    private TeacherService CreateService(Mock<IRepository<Teacher>> repository) =>
        new(repository.Object, _transactionLog);

    [Fact]
    public void AddTeacher_ValidTeacher_Succeeds()
    {
        var repository = new Mock<IRepository<Teacher>>();
        repository.Setup(r => r.GetAll()).Returns(Enumerable.Empty<Teacher>());
        var service = CreateService(repository);

        var result = service.AddTeacher(MakeTeacher());

        Assert.True(result.Success);
        repository.Verify(r => r.Add(It.IsAny<Teacher>()), Times.Once);
    }

    [Fact]
    public void AddTeacher_DuplicateEmail_IsRejected()
    {
        var repository = new Mock<IRepository<Teacher>>();
        repository.Setup(r => r.GetAll()).Returns(new[] { MakeTeacher(id: 1) });
        var service = CreateService(repository);

        var result = service.AddTeacher(MakeTeacher());

        Assert.False(result.Success);
        Assert.Contains("already in use", result.Error);
        repository.Verify(r => r.Add(It.IsAny<Teacher>()), Times.Never);
    }

    [Fact]
    public void AddTeacher_EmptyDesignation_IsRejected()
    {
        var repository = new Mock<IRepository<Teacher>>();
        repository.Setup(r => r.GetAll()).Returns(Enumerable.Empty<Teacher>());
        var service = CreateService(repository);

        var result = service.AddTeacher(MakeTeacher(designation: " "));

        Assert.False(result.Success);
        repository.Verify(r => r.Add(It.IsAny<Teacher>()), Times.Never);
    }

    [Fact]
    public void DeleteTeacher_MissingId_FailsCleanly()
    {
        var repository = new Mock<IRepository<Teacher>>();
        repository.Setup(r => r.GetById(99)).Returns((Teacher?)null);
        var service = CreateService(repository);

        var result = service.DeleteTeacher(99);

        Assert.False(result.Success);
        repository.Verify(r => r.Delete(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void TransactionLog_RecordsTeacherMutation()
    {
        var repository = new Mock<IRepository<Teacher>>();
        repository.Setup(r => r.GetAll()).Returns(Enumerable.Empty<Teacher>());
        var service = CreateService(repository);

        service.AddTeacher(MakeTeacher());

        Assert.Single(_transactionLog.Entries);
        Assert.Contains("Add", _transactionLog.Entries[0]);
    }
}
