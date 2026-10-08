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
    public void UpdateTeacher_MissingId_FailsCleanly()
    {
        var repository = new Mock<IRepository<Teacher>>();
        repository.Setup(r => r.GetById(99)).Returns((Teacher?)null);
        var service = CreateService(repository);

        var result = service.UpdateTeacher(MakeTeacher(id: 99));

        Assert.False(result.Success);
        repository.Verify(r => r.Update(It.IsAny<Teacher>()), Times.Never);
    }

    [Fact]
    public void UpdateTeacher_DuplicateEmail_IsRejected()
    {
        var repository = new Mock<IRepository<Teacher>>();
        var existing = MakeTeacher(id: 1, email: "a@example.com");
        var other = MakeTeacher(id: 2, email: "b@example.com");
        repository.Setup(r => r.GetById(1)).Returns(existing);
        repository.Setup(r => r.GetAll()).Returns(new[] { existing, other });
        var service = CreateService(repository);

        var result = service.UpdateTeacher(MakeTeacher(id: 1, email: "b@example.com"));

        Assert.False(result.Success);
        repository.Verify(r => r.Update(It.IsAny<Teacher>()), Times.Never);
    }

    [Fact]
    public void UpdateTeacher_ValidChange_Succeeds()
    {
        var repository = new Mock<IRepository<Teacher>>();
        var existing = MakeTeacher(id: 1);
        repository.Setup(r => r.GetById(1)).Returns(existing);
        repository.Setup(r => r.GetAll()).Returns(new[] { existing });
        var service = CreateService(repository);

        var result = service.UpdateTeacher(MakeTeacher(id: 1, designation: "Senior Lecturer"));

        Assert.True(result.Success);
        repository.Verify(r => r.Update(It.IsAny<Teacher>()), Times.Once);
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
    public void DeleteTeacher_ExistingId_Succeeds()
    {
        var repository = new Mock<IRepository<Teacher>>();
        repository.Setup(r => r.GetById(1)).Returns(MakeTeacher(id: 1));
        var service = CreateService(repository);

        var result = service.DeleteTeacher(1);

        Assert.True(result.Success);
        repository.Verify(r => r.Delete(1), Times.Once);
    }

    [Fact]
    public void GetAll_And_GetById_DelegateToRepository()
    {
        var teacher = MakeTeacher(id: 1);
        var repository = new Mock<IRepository<Teacher>>();
        repository.Setup(r => r.GetAll()).Returns(new[] { teacher });
        repository.Setup(r => r.GetById(1)).Returns(teacher);
        var service = CreateService(repository);

        Assert.Single(service.GetAll());
        Assert.Same(teacher, service.GetById(1));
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
