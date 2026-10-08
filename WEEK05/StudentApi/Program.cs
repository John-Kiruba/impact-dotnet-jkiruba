using StudentApi.Data;
using StudentApi.Models;
using StudentApi.Services;

// Program.cs is the composition root. Middleware pipeline order:
//   1. UseSwagger/UseSwaggerUI - serves the OpenAPI doc + Swagger UI (dev only)
//   2. UseHttpsRedirection     - redirects http:// requests to https://
//   3. UseAuthorization        - would check auth if any endpoint required it
//   4. MapControllers          - routes the request to a controller action
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// The repository owns the in-memory store, so it must be a Singleton - a
// Scoped (per-request) lifetime would hand every request a fresh, empty
// dictionary and "lose" every student added by an earlier request.
builder.Services.AddSingleton<IRepository<Student>, InMemoryRepository<Student>>();
builder.Services.AddSingleton<IRepository<Teacher>, InMemoryRepository<Teacher>>();

// The services only forward to the repository they're given and keep no
// state of their own, so Scoped (one instance per HTTP request) is the
// conventional, safe default.
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<ITeacherService, TeacherService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
