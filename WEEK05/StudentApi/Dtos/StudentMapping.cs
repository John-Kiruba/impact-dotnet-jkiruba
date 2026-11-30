using StudentApi.Models;

namespace StudentApi.Dtos;

// Manual entity<->DTO mapping (no AutoMapper): explicit about exactly
// which fields cross the wire in each direction.
public static class StudentMapping
{
    public static Student ToEntity(this StudentCreateDto dto) => new()
    {
        Name = dto.Name,
        Age = dto.Age,
        Score = dto.Score,
        RollNumber = dto.RollNumber,
        Email = dto.Email,
    };

    public static StudentReadDto ToReadDto(this Student student) => new()
    {
        Id = student.Id,
        Name = student.Name,
        Age = student.Age,
        Score = student.Score,
        RollNumber = student.RollNumber,
        Email = student.Email,
    };
}
