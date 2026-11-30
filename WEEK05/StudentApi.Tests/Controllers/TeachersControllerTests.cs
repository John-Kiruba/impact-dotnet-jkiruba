using Microsoft.AspNetCore.Mvc;
using StudentApi.Controllers;
using StudentApi.Data;
using StudentApi.Dtos;
using StudentApi.Models;
using StudentApi.Services;

namespace StudentApi.Tests.Controllers;

public class TeachersControllerTests
{
    private static TeachersController CreateController() =>
        new(new TeacherService(new InMemoryRepository<Teacher>()));

    private static TeacherCreateDto MakeDto(string email = "meera@example.com") => new()
    {
        Name = "Dr. Meera Nair",
        Email = email,
        Designation = "Lecturer",
    };

    [Fact]
    public void Create_Valid_ReturnsCreated()
    {
        var controller = CreateController();

        var response = controller.Create(MakeDto()).Result;

        Assert.IsType<CreatedAtActionResult>(response);
    }

    [Fact]
    public void Create_DuplicateEmail_ReturnsBadRequest()
    {
        var controller = CreateController();
        controller.Create(MakeDto());

        var response = controller.Create(MakeDto()).Result;

        Assert.IsType<BadRequestObjectResult>(response);
    }

    [Fact]
    public void GetById_Missing_ReturnsNotFound()
    {
        var controller = CreateController();

        Assert.IsType<NotFoundResult>(controller.GetById(99).Result);
    }

    [Fact]
    public void Update_Existing_ReturnsNoContent()
    {
        var controller = CreateController();
        var created = (CreatedAtActionResult)controller.Create(MakeDto()).Result!;
        var dto = (TeacherReadDto)created.Value!;

        Assert.IsType<NoContentResult>(controller.Update(dto.Id, MakeDto()));
    }

    [Fact]
    public void Update_Missing_ReturnsNotFound()
    {
        var controller = CreateController();

        Assert.IsType<NotFoundObjectResult>(controller.Update(99, MakeDto()));
    }

    [Fact]
    public void GetAll_ReturnsOk()
    {
        var controller = CreateController();

        Assert.IsType<OkObjectResult>(controller.GetAll().Result);
    }

    [Fact]
    public void Delete_Existing_ReturnsNoContent()
    {
        var controller = CreateController();
        var created = (CreatedAtActionResult)controller.Create(MakeDto()).Result!;
        var dto = (TeacherReadDto)created.Value!;

        Assert.IsType<NoContentResult>(controller.Delete(dto.Id));
    }

    [Fact]
    public void Delete_Missing_ReturnsNotFound()
    {
        var controller = CreateController();

        Assert.IsType<NotFoundObjectResult>(controller.Delete(99));
    }
}
