# Week 5 — Student API (ASP.NET Core Web API + Design Patterns)

Unsecured on purpose: no auth, no database (in-memory only). Promotes
the Week-4 console app's Service/Repository layers into a REST API and
applies the Week-3 Strategy pattern to a real API concern.

```
WEEK05/
  WEEK05.sln
  StudentApi/
    Controllers/   StudentsController, TeachersController - no business logic
    Models/        Student, Teacher - data + validation attributes
    Dtos/          StudentCreateDto/StudentReadDto, TeacherCreateDto/TeacherReadDto,
                   StudentMapping/TeacherMapping (manual entity<->DTO mapping)
    Services/      IStudentService/StudentService, ITeacherService/TeacherService,
                   ServiceResult, Grading/ (IGradeStrategy, Percentage/Gpa, Factory)
    Data/          IRepository<T>, InMemoryRepository<T> (thread-safe, Singleton)
    Program.cs     composition root - DI, middleware pipeline, Swagger
  StudentApi.Tests/   xUnit + Moq, service/strategy/controller/DTO tests
```

```bash
dotnet build WEEK05.sln
dotnet run --project StudentApi/StudentApi.csproj
# Swagger UI: https://localhost:<port>/swagger  (port from launchSettings.json; "swagger" is the launch URL)
dotnet test WEEK05.sln
```

## Status-code map

| Verb | Route | 200 | 201 | 204 | 400 | 404 |
|---|---|---|---|---|---|---|
| GET | `api/students` | list (maybe empty) | | | | |
| GET | `api/students/search?name=` | list (hit/miss/all) | | | | |
| GET | `api/students/{id}` | found | | | | missing |
| GET | `api/students/{id}/grade?system=` | found | | | | missing |
| POST | `api/students` | | created + `Location` header | | invalid body / duplicate roll number | |
| PUT | `api/students/{id}` | | | updated | invalid body / duplicate roll number | missing |
| DELETE | `api/students/{id}` | | | deleted | | missing |

`api/teachers` follows the identical map (unique email instead of roll
number).

## Design notes

- **Repository pattern**: `IRepository<T>`/`InMemoryRepository<T>` hide
  storage behind an interface; registered as a **Singleton** (it owns
  the store) with a `lock` around mutations since, unlike Week 4's
  console app, a web API serves concurrent requests.
- **Strategy + Factory**: `IGradeStrategy` (Percentage vs GPA) is
  selected per-request by `GradeStrategyFactory` from a `GradeSystem`
  query parameter - `StudentsController` never references a concrete
  strategy type, so a new grading scheme is a new strategy + one factory
  branch, nothing else.
- **DTOs vs entities**: `StudentCreateDto` (in) / `StudentReadDto` (out)
  are mapped manually (`StudentMapping`); `Student.InternalAdmissionNotes`
  is never mapped onto the read DTO and is confirmed absent from every
  response (`StudentMappingTests`).
- **Validation**: `[Required]`, `[Range(5,100)]`, `[EmailAddress]` on
  `Student`/`StudentCreateDto`; with `[ApiController]` present, an
  invalid body is rejected with 400 before the action method runs - no
  manual validation code.
- **Logging**: `ILogger<StudentsController>` logs on create and on a
  404.

## Test coverage

`dotnet test --collect:"XPlat Code Coverage"` against `StudentApi.Tests`:

| Class | Line coverage |
|---|---|
| `StudentService` | 97% |
| `TeacherService` | 92% |
| `ServiceResult` / `ServiceResult<T>` | 100% |
| `PercentageGradeStrategy` / `GpaGradeStrategy` | 100% |
| `GradeStrategyFactory` | 83% |
| `StudentMapping` / `TeacherMapping` | 100% |
| `StudentsController` | 81% |
| `TeachersController` | 100% |

All comfortably clear the >=80% target (service + the applied
Strategy/Factory, plus a small set of controller tests per outcome, per
the Week-5 testing focus).
