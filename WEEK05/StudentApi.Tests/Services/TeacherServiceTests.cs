using Moq;
using StudentApi.Data;
using StudentApi.Models;
using StudentApi.Services;

namespace StudentApi.Tests.Services;

public class TeacherServiceTests
{
    private static Teacher MakeTeacher(int id = 0, string email = "meera@example.com", string name = "Dr. Meera Nair") =>
        new() { Id = id, Name = name, Email = email, Designation = "Lecturer" };

    [Fact]
    public void AddTeacher_ValidTeacher_Succeeds()
    {
        var repository = new Mock<IRepository<Teacher>>();
        repository.Setup(r => r.GetAll()).Returns(Enumerable.Empty<Teacher>());
        var service = new TeacherService(repository.Object);

        var result = service.AddTeacher(MakeTeacher());

        Assert.True(result.Success);
        repository.Verify(r => r.Add(It.IsAny<Teacher>()), Times.Once);
    }

    [Fact]
    public void AddTeacher_DuplicateEmail_IsRejected()
    {
        var repository = new Mock<IRepository<Teacher>>();
        repository.Setup(r => r.GetAll()).Returns(new[] { MakeTeacher(id: 1) });
        var service = new TeacherService(repository.Object);

        var result = service.AddTeacher(MakeTeacher());

        Assert.False(result.Success);
        repository.Verify(r => r.Add(It.IsAny<Teacher>()), Times.Never);
    }

    [Fact]
    public void AddTeacher_EmptyNameOrDesignation_IsRejected()
    {
        var repository = new Mock<IRepository<Teacher>>();
        repository.Setup(r => r.GetAll()).Returns(Enumerable.Empty<Teacher>());
        var service = new TeacherService(repository.Object);

        Assert.False(service.AddTeacher(MakeTeacher(name: " ")).Success);
        Assert.False(service.AddTeacher(new Teacher { Name = "X", Email = "x@example.com", Designation = "" }).Success);
        repository.Verify(r => r.Add(It.IsAny<Teacher>()), Times.Never);
    }

    [Fact]
    public void UpdateTeacher_DuplicateEmail_IsRejected()
    {
        var a = MakeTeacher(id: 1, email: "a@example.com");
        var b = MakeTeacher(id: 2, email: "b@example.com");
        var repository = new Mock<IRepository<Teacher>>();
        repository.Setup(r => r.GetById(1)).Returns(a);
        repository.Setup(r => r.GetAll()).Returns(new[] { a, b });
        var service = new TeacherService(repository.Object);

        var result = service.UpdateTeacher(MakeTeacher(id: 1, email: "B@example.com"));

        Assert.False(result.Success);
        Assert.False(result.IsNotFound);
    }

    [Fact]
    public void UpdateTeacher_EmptyName_IsRejected()
    {
        var repository = new Mock<IRepository<Teacher>>();
        repository.Setup(r => r.GetById(1)).Returns(MakeTeacher(id: 1));
        var service = new TeacherService(repository.Object);

        Assert.False(service.UpdateTeacher(MakeTeacher(id: 1, name: "")).Success);
    }

    [Fact]
    public void UpdateTeacher_MissingId_FailsCleanly()
    {
        var repository = new Mock<IRepository<Teacher>>();
        repository.Setup(r => r.GetById(99)).Returns((Teacher?)null);
        var service = new TeacherService(repository.Object);

        var result = service.UpdateTeacher(MakeTeacher(id: 99));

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
        var service = new TeacherService(repository.Object);

        var result = service.UpdateTeacher(MakeTeacher(id: 1));

        Assert.True(result.Success);
        repository.Verify(r => r.Update(It.IsAny<Teacher>()), Times.Once);
    }

    [Fact]
    public void DeleteTeacher_MissingId_FailsCleanly()
    {
        var repository = new Mock<IRepository<Teacher>>();
        repository.Setup(r => r.GetById(99)).Returns((Teacher?)null);
        var service = new TeacherService(repository.Object);

        var result = service.DeleteTeacher(99);

        Assert.False(result.Success);
        repository.Verify(r => r.Delete(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public void DeleteTeacher_ExistingId_Succeeds()
    {
        var repository = new Mock<IRepository<Teacher>>();
        repository.Setup(r => r.GetById(1)).Returns(MakeTeacher(id: 1));
        var service = new TeacherService(repository.Object);

        var result = service.DeleteTeacher(1);

        Assert.True(result.Success);
        repository.Verify(r => r.Delete(1), Times.Once);
    }
}
