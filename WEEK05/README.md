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
  StudentApi.Tests/   xUnit + Moq + WebApplicationFactory: service/strategy/controller/DTO/integration tests
  StudentApi.postman_collection.json   every endpoint + expected status code
```

```bash
dotnet build WEEK05.sln
dotnet run --project StudentApi --launch-profile https
dotnet test WEEK05.sln
```

## Swagger / Postman

- **Swagger UI:** <https://localhost:7051/swagger> (`https` profile) or
  <http://localhost:5180/swagger> (`http` profile). The `///` XML comments
  on the controllers show up there, including the search endpoint and the
  status codes each action can return.
- **OpenAPI JSON:** `/swagger/v1/swagger.json`
- **Postman collection:** [`StudentApi.postman_collection.json`](StudentApi.postman_collection.json).
  Import it, then run it top to bottom: each request has a test checking
  its expected status code, and *Create* saves the new id into
  `{{studentId}}` for the requests after it. `baseUrl` defaults to
  `http://localhost:5180`.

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
  manual validation code (proved end to end in
  `StudentsApiIntegrationTests`). Removing `[ApiController]` makes the
  action run anyway with `ModelState.IsValid == false`, and the bad data
  reaches the service. The Week-4 rules (non-empty name, age 5–100,
  unique roll number) still live in `StudentService` as well, so they
  hold for any caller.
- **404 vs 400**: the service returns `ServiceResult.NotFound(...)` for
  a missing id. The controller maps that typed `IsNotFound` flag to 404
  and any other failure to 400. It never inspects the error text.
- **Logging**: `ILogger<StudentsController>` logs on create and on a
  404.

## Test coverage

`dotnet test --collect:"XPlat Code Coverage"` against `StudentApi.Tests`
(65 tests: unit tests on the service, strategies, factory and DTO
mapping, controller status-code tests, plus `WebApplicationFactory`
integration tests through the real pipeline). Assembly line coverage: **98%**.

| Class | Line coverage |
|---|---|
| `StudentService` | 100% |
| `TeacherService` | 100% |
| `ServiceResult` / `ServiceResult<T>` | 100% |
| `PercentageGradeStrategy` / `GpaGradeStrategy` | 100% |
| `GradeStrategyFactory` | 83% (the unreachable default branch) |
| `StudentMapping` / `TeacherMapping` | 100% |
| `StudentsController` | 92% |
| `TeachersController` | 100% |
| `InMemoryRepository<T>` | 97% |

Every class is above the 80% target.
