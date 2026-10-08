using StudentApi.Dtos;
using StudentApi.Models;

namespace StudentApi.Tests.Dtos;

public class TeacherMappingTests
{
    [Fact]
    public void ToReadDto_CarriesOverFields()
    {
        var teacher = new Teacher { Id = 3, Name = "Dr. Meera Nair", Email = "meera@example.com", Designation = "Dean" };

        var dto = teacher.ToReadDto();

        Assert.Equal(3, dto.Id);
        Assert.Equal("Dr. Meera Nair", dto.Name);
        Assert.Equal("meera@example.com", dto.Email);
        Assert.Equal("Dean", dto.Designation);
    }

    [Fact]
    public void ToEntity_DoesNotSetId()
    {
        var dto = new TeacherCreateDto { Name = "Prof. Dev", Email = "dev@example.com", Designation = "Lecturer" };

        var teacher = dto.ToEntity();

        Assert.Equal(0, teacher.Id);
    }
}
