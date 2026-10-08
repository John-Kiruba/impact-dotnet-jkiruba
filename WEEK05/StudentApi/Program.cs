using StudentApi.Data;
using StudentApi.Models;
using StudentApi.Services;

// Program.cs is the composition root. Middleware pipeline order:
//   1. UseHttpsRedirection - redirects http:// requests to https://
//   2. UseAuthorization    - would check auth if any endpoint required it
//   3. MapControllers      - routes the request to a controller action
// Swagger/OpenAPI is enabled on Day 4 once there's a real API to document.
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// The repository owns the in-memory store, so it must be a Singleton - a
// Scoped (per-request) lifetime would hand every request a fresh, empty
// dictionary and "lose" every student added by an earlier request.
builder.Services.AddSingleton<IRepository<Student>, InMemoryRepository<Student>>();

// The service only forwards to the repository it's given and keeps no
// state of its own, so Scoped (one instance per HTTP request) is the
// conventional, safe default.
builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
