using StudentApi.Models;

namespace StudentApi.Dtos;

public static class TeacherMapping
{
    public static Teacher ToEntity(this TeacherCreateDto dto) => new()
    {
        Name = dto.Name,
        Email = dto.Email,
        Designation = dto.Designation,
    };

    public static TeacherReadDto ToReadDto(this Teacher teacher) => new()
    {
        Id = teacher.Id,
        Name = teacher.Name,
        Email = teacher.Email,
        Designation = teacher.Designation,
    };
}
