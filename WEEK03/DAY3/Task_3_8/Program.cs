using Task_3_8;

IUnitOfWork uow = new UnitOfWork();

uow.Students.Add(new Student { Name = "Ananya Rao", Course = "B.Tech CSE" });
uow.Students.Add(new Student { Name = "Kabir Singh", Course = "B.Tech ECE" });

uow.Courses.Add(new Course { Title = "Data Structures", Credits = 4 });
uow.Courses.Add(new Course { Title = "Operating Systems", Credits = 3 });

uow.Save();

Console.WriteLine("\n=== Students ===");
foreach (var s in uow.Students.GetAll())
    Console.WriteLine(s);

Console.WriteLine("\n=== Courses ===");
foreach (var c in uow.Courses.GetAll())
    Console.WriteLine(c);

var student = uow.Students.GetById(1);
if (student is not null)
{
    student.Course = "B.Tech AI/ML";
    uow.Students.Update(student);
    uow.Save();
    Console.WriteLine($"\nUpdated: {uow.Students.GetById(1)}");
}

uow.Courses.Delete(2);
uow.Save();
Console.WriteLine($"\nCourses remaining: {uow.Courses.GetAll().Count()}");
