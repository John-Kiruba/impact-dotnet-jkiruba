using System.Text.Json;
using StudentApi.Dtos;
using StudentApi.Models;

namespace StudentApi.Tests.Dtos;

public class StudentMappingTests
{
    [Fact]
    public void ToReadDto_NeverLeaksInternalField()
    {
        var student = new Student
        {
            Id = 1,
            Name = "Asha Rao",
            Age = 16,
            Score = 90,
            RollNumber = "R-001",
            Email = "asha@example.com",
            InternalAdmissionNotes = "TOP-SECRET-REMARK",
        };

        var dto = student.ToReadDto();
        var json = JsonSerializer.Serialize(dto);

        Assert.DoesNotContain("TOP-SECRET-REMARK", json);
        Assert.DoesNotContain("InternalAdmissionNotes", json);
        Assert.DoesNotContain("internalAdmissionNotes", json);
    }

    [Fact]
    public void ToReadDto_CarriesOverPublicFields()
    {
        var student = new Student { Id = 7, Name = "Ben", Age = 17, Score = 60, RollNumber = "R-2", Email = "b@example.com" };

        var dto = student.ToReadDto();

        Assert.Equal(7, dto.Id);
        Assert.Equal("Ben", dto.Name);
        Assert.Equal(17, dto.Age);
        Assert.Equal(60, dto.Score);
        Assert.Equal("R-2", dto.RollNumber);
        Assert.Equal("b@example.com", dto.Email);
    }

    [Fact]
    public void ToEntity_DoesNotSetIdOrInternalField()
    {
        var dto = new StudentCreateDto { Name = "Chen", Age = 15, Score = 70, RollNumber = "R-3", Email = "c@example.com" };

        var student = dto.ToEntity();

        Assert.Equal(0, student.Id);
        Assert.Equal(string.Empty, student.InternalAdmissionNotes);
    }
}
