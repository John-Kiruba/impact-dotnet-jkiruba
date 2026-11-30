using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using StudentApi.Dtos;

namespace StudentApi.Tests.Integration;

// End-to-end through the real pipeline (routing, model binding,
// [ApiController] validation, DI). Task 5.6's automatic 400 can only be
// proven here - a controller unit test bypasses model validation.
public class StudentsApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public StudentsApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    private static object ValidBody(string roll) => new
    {
        name = "Asha Rao",
        age = 16,
        score = 82,
        rollNumber = roll,
        email = "asha@example.com",
    };

    [Theory]
    [InlineData(4, "asha@example.com", "Asha")]       // [Range(5,100)]
    [InlineData(16, "not-an-email", "Asha")]          // [EmailAddress]
    [InlineData(16, "asha@example.com", null)]        // [Required]
    public async Task Post_InvalidBody_Returns400Automatically(int age, string email, string? name)
    {
        var response = await _client.PostAsJsonAsync("/api/students",
            new { name, age, score = 50, rollNumber = "R-X", email });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task FullCrud_ReturnsExpectedStatusCodes()
    {
        var roll = $"R-{Guid.NewGuid():N}";

        // POST -> 201 + Location
        var created = await _client.PostAsJsonAsync("/api/students", ValidBody(roll));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);
        var dto = await created.Content.ReadFromJsonAsync<StudentReadDto>();

        // POST duplicate roll -> 400
        var duplicate = await _client.PostAsJsonAsync("/api/students", ValidBody(roll));
        Assert.Equal(HttpStatusCode.BadRequest, duplicate.StatusCode);

        // GET {id} -> 200, internal field never in the JSON
        var get = await _client.GetAsync(created.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        Assert.DoesNotContain("internalAdmissionNotes", await get.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);

        // GET grade via strategy chosen per request
        var gpa = await _client.GetStringAsync($"/api/students/{dto!.Id}/grade?system=Gpa");
        Assert.Contains("GPA", gpa);

        // PUT -> 204, PUT missing -> 404
        Assert.Equal(HttpStatusCode.NoContent, (await _client.PutAsJsonAsync($"/api/students/{dto.Id}", ValidBody(roll))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.PutAsJsonAsync("/api/students/99999", ValidBody("R-none"))).StatusCode);

        // DELETE -> 204, then GET/DELETE -> 404
        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync($"/api/students/{dto.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/students/{dto.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.DeleteAsync($"/api/students/{dto.Id}")).StatusCode);
    }

    [Fact]
    public async Task Search_IsCaseInsensitive_AndMissReturnsEmpty()
    {
        await _client.PostAsJsonAsync("/api/students", new
        {
            name = "Zephyr Quill", age = 20, score = 60, rollNumber = $"R-{Guid.NewGuid():N}", email = "z@example.com",
        });

        var hits = await _client.GetFromJsonAsync<List<StudentReadDto>>("/api/students/search?name=zePHyr");
        var misses = await _client.GetFromJsonAsync<List<StudentReadDto>>("/api/students/search?name=nobody-has-this-name");

        Assert.Contains(hits!, s => s.Name == "Zephyr Quill");
        Assert.Empty(misses!);
    }

    [Fact]
    public async Task Swagger_DocumentsSearchEndpoint()
    {
        var swagger = await _client.GetStringAsync("/swagger/v1/swagger.json");

        // [Route("api/[controller]")] keeps the class's casing: /api/Students/search
        Assert.Contains("/api/students/search", swagger, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Case-insensitive search by name", swagger);
    }
}
