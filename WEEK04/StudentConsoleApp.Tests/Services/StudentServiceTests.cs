using Moq;
using StudentConsoleApp.Data;
using StudentConsoleApp.Models;
using StudentConsoleApp.Services;

namespace StudentConsoleApp.Tests.Services;

public class StudentServiceTests
{
    private readonly TransactionLog _transactionLog = new();

    private static Student MakeStudent(int id = 0, string roll = "R-001", string name = "Asha Rao", int age = 16) =>
        new() { Id = id, Name = name, RollNumber = roll, Age = age, Email = "asha@example.com" };

    private StudentService CreateService(Mock<IRepository<Student>> repository) =>
        new(repository.Object, _transactionLog);

    [Fact]
    public void AddStudent_ValidStudent_Succeeds()
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetAll()).Returns(Enumerable.Empty<Student>());
        var service = CreateService(repository);

        var result = service.AddStudent(MakeStudent());

        Assert.True(result.Success);
        repository.Verify(r => r.Add(It.IsAny<Student>()), Times.Once);
    }

    [Fact]
    public void AddStudent_DuplicateRollNumber_IsRejected()
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetAll()).Returns(new[] { MakeStudent(id: 1, roll: "R-001") });
        var service = CreateService(repository);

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
        var service = CreateService(repository);

        var result = service.AddStudent(MakeStudent(name: " "));

        Assert.False(result.Success);
        repository.Verify(r => r.Add(It.IsAny<Student>()), Times.Never);
    }

    [Fact]
    public void AddStudent_InvalidAge_IsRejected()
    {
        // Age is never set, so it holds the default 0: this is how an
        // out-of-range age reaches the service without tripping the
        // model's own setter guard (e.g. an object built by a deserializer).
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetAll()).Returns(Enumerable.Empty<Student>());
        var service = CreateService(repository);

        var result = service.AddStudent(new Student { Name = "Asha Rao", RollNumber = "R-001", Email = "a@example.com" });

        Assert.False(result.Success);
        Assert.Contains("Age", result.Error);
        repository.Verify(r => r.Add(It.IsAny<Student>()), Times.Never);
    }

    [Fact]
    public void UpdateStudent_ValidChange_Succeeds()
    {
        var existing = MakeStudent(id: 1);
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetById(1)).Returns(existing);
        repository.Setup(r => r.GetAll()).Returns(new[] { existing });
        var service = CreateService(repository);

        var result = service.UpdateStudent(MakeStudent(id: 1, name: "Asha R."));

        Assert.True(result.Success);
        repository.Verify(r => r.Update(It.IsAny<Student>()), Times.Once);
    }

    [Fact]
    public void UpdateStudent_DuplicateRollNumber_IsRejected()
    {
        var first = MakeStudent(id: 1, roll: "R-001");
        var second = MakeStudent(id: 2, roll: "R-002");
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetById(1)).Returns(first);
        repository.Setup(r => r.GetAll()).Returns(new[] { first, second });
        var service = CreateService(repository);

        var result = service.UpdateStudent(MakeStudent(id: 1, roll: "R-002"));

        Assert.False(result.Success);
        repository.Verify(r => r.Update(It.IsAny<Student>()), Times.Never);
    }

    [Fact]
    public void UpdateStudent_EmptyName_IsRejected()
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetById(1)).Returns(MakeStudent(id: 1));
        var service = CreateService(repository);

        var result = service.UpdateStudent(MakeStudent(id: 1, name: ""));

        Assert.False(result.Success);
        repository.Verify(r => r.Update(It.IsAny<Student>()), Times.Never);
    }

    [Fact]
    public void UpdateStudent_InvalidAge_IsRejected()
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetById(1)).Returns(MakeStudent(id: 1));
        var service = CreateService(repository);

        var result = service.UpdateStudent(new Student { Id = 1, Name = "Asha Rao", RollNumber = "R-001" });

        Assert.False(result.Success);
        repository.Verify(r => r.Update(It.IsAny<Student>()), Times.Never);
    }

    [Fact]
    public void GetAll_And_GetById_DelegateToRepository()
    {
        var student = MakeStudent(id: 1);
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetAll()).Returns(new[] { student });
        repository.Setup(r => r.GetById(1)).Returns(student);
        var service = CreateService(repository);

        Assert.Single(service.GetAll());
        Assert.Same(student, service.GetById(1));
    }

    [Fact]
    public void UpdateStudent_MissingId_FailsCleanly()
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetById(99)).Returns((Student?)null);
        var service = CreateService(repository);

        var result = service.UpdateStudent(MakeStudent(id: 99));

        Assert.False(result.Success);
        repository.Verify(r => r.Update(It.IsAny<Student>()), Times.Never);
    }

    [Fact]
    public void DeleteStudent_MissingId_FailsCleanly()
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetById(99)).Returns((Student?)null);
        var service = CreateService(repository);

        var result = service.DeleteStudent(99);

        Assert.False(result.Success);
        repository.Verify(r => r.Delete(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void DeleteStudent_ExistingId_Succeeds()
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetById(1)).Returns(MakeStudent(id: 1));
        var service = CreateService(repository);

        var result = service.DeleteStudent(1);

        Assert.True(result.Success);
        repository.Verify(r => r.Delete(1), Times.Once);
    }

    [Fact]
    public void TransactionLog_RecordsEveryMutation_InOrder()
    {
        var student = MakeStudent(id: 1, roll: "R-001");
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetAll()).Returns(Enumerable.Empty<Student>());
        repository.Setup(r => r.GetById(1)).Returns(student);
        var service = CreateService(repository);

        service.AddStudent(student);
        service.UpdateStudent(student);
        service.DeleteStudent(1);

        Assert.Collection(
            _transactionLog.Entries,
            e => Assert.Contains("Add", e),
            e => Assert.Contains("Update", e),
            e => Assert.Contains("Delete", e));
    }

    [Fact]
    public void TransactionLog_RejectedMutation_IsNotRecorded()
    {
        var repository = new Mock<IRepository<Student>>();
        repository.Setup(r => r.GetAll()).Returns(new[] { MakeStudent(id: 1, roll: "R-001") });
        var service = CreateService(repository);

        service.AddStudent(MakeStudent(roll: "R-001"));

        Assert.Empty(_transactionLog.Entries);
    }
}
