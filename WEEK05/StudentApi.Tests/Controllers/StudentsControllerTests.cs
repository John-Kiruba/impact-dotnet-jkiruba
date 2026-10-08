using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using StudentApi.Controllers;
using StudentApi.Data;
using StudentApi.Dtos;
using StudentApi.Models;
using StudentApi.Services;

namespace StudentApi.Tests.Controllers;

// Controller tests use the real StudentService + InMemoryRepository
// ("an in-memory service") rather than a mock - the focus here is the
// status code the controller returns for each outcome, not the business
// rule itself (that's StudentServiceTests's job).
public class StudentsControllerTests
{
    private static StudentsController CreateController() =>
        new(new StudentService(new InMemoryRepository<Student>()), NullLogger<StudentsController>.Instance);

    private static StudentCreateDto MakeDto(string roll = "R-001", string name = "Asha Rao") => new()
    {
        Name = name,
        Age = 16,
        Score = 70,
        RollNumber = roll,
        Email = "asha@example.com",
    };

    [Fact]
    public void GetAll_ReturnsOk()
    {
        var controller = CreateController();

        var response = controller.GetAll().Result;

        Assert.IsType<OkObjectResult>(response);
    }

    [Fact]
    public void GetById_Missing_ReturnsNotFound()
    {
        var controller = CreateController();

        var response = controller.GetById(99).Result;

        Assert.IsType<NotFoundResult>(response);
    }

    [Fact]
    public void GetById_Existing_ReturnsOk()
    {
        var controller = CreateController();
        var created = (CreatedAtActionResult)controller.Create(MakeDto()).Result!;
        var createdDto = (StudentReadDto)created.Value!;

        var response = controller.GetById(createdDto.Id).Result;

        Assert.IsType<OkObjectResult>(response);
    }

    [Fact]
    public void Create_Valid_ReturnsCreatedWithLocation()
    {
        var controller = CreateController();

        var response = controller.Create(MakeDto()).Result;

        var created = Assert.IsType<CreatedAtActionResult>(response);
        Assert.Equal(nameof(StudentsController.GetById), created.ActionName);
    }

    [Fact]
    public void Create_DuplicateRollNumber_ReturnsBadRequest()
    {
        var controller = CreateController();
        controller.Create(MakeDto());

        var response = controller.Create(MakeDto()).Result;

        Assert.IsType<BadRequestObjectResult>(response);
    }

    [Fact]
    public void Update_Existing_ReturnsNoContent()
    {
        var controller = CreateController();
        var created = (CreatedAtActionResult)controller.Create(MakeDto()).Result!;
        var createdDto = (StudentReadDto)created.Value!;

        var response = controller.Update(createdDto.Id, MakeDto());

        Assert.IsType<NoContentResult>(response);
    }

    [Fact]
    public void Update_Missing_ReturnsNotFound()
    {
        var controller = CreateController();

        var response = controller.Update(99, MakeDto());

        Assert.IsType<NotFoundObjectResult>(response);
    }

    [Fact]
    public void Delete_Existing_ReturnsNoContent()
    {
        var controller = CreateController();
        var created = (CreatedAtActionResult)controller.Create(MakeDto()).Result!;
        var createdDto = (StudentReadDto)created.Value!;

        var response = controller.Delete(createdDto.Id);

        Assert.IsType<NoContentResult>(response);
    }

    [Fact]
    public void Delete_Missing_ReturnsNotFound()
    {
        var controller = CreateController();

        var response = controller.Delete(99);

        Assert.IsType<NotFoundObjectResult>(response);
    }

    [Fact]
    public void Search_ReturnsOk_RegardlessOfMatches()
    {
        var controller = CreateController();
        controller.Create(MakeDto());

        Assert.IsType<OkObjectResult>(controller.Search("asha").Result);
        Assert.IsType<OkObjectResult>(controller.Search("nomatch").Result);
        Assert.IsType<OkObjectResult>(controller.Search(null).Result);
    }
}
