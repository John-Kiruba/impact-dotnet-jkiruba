public class Employee
{
    public string Name { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public DateTime JoiningDate { get; set; }
}

public class Program
{
    public static void Main()
    {
        var employees = new List<Employee>
        {
            new Employee { Name = "Ravi", Department = "Engineering", Salary = 65000m, JoiningDate = new DateTime(2019, 3, 12) },
            new Employee { Name = "Priya", Department = "Engineering", Salary = 72000m, JoiningDate = new DateTime(2018, 7, 1) },
            new Employee { Name = "Aman", Department = "Sales", Salary = 48000m, JoiningDate = new DateTime(2021, 1, 15) },
            new Employee { Name = "Sneha", Department = "Sales", Salary = 55000m, JoiningDate = new DateTime(2020, 9, 23) },
            new Employee { Name = "Karan", Department = "HR", Salary = 40000m, JoiningDate = new DateTime(2022, 5, 3) },
            new Employee { Name = "Meera", Department = "HR", Salary = 45000m, JoiningDate = new DateTime(2017, 11, 30) },
            new Employee { Name = "Vikram", Department = "Engineering", Salary = 51000m, JoiningDate = new DateTime(2023, 2, 20) },
            new Employee { Name = "Divya", Department = "Finance", Salary = 60000m, JoiningDate = new DateTime(2016, 6, 10) },
            new Employee { Name = "Rahul", Department = "Finance", Salary = 47000m, JoiningDate = new DateTime(2021, 8, 18) },
            new Employee { Name = "Anita", Department = "Sales", Salary = 62000m, JoiningDate = new DateTime(2015, 4, 5) }
        };

        var highEarnersQuery = from e in employees
                                where e.Salary > 50000m
                                orderby e.Salary descending
                                select e;

        var highEarnersMethod = employees
            .Where(e => e.Salary > 50000m)
            .OrderByDescending(e => e.Salary);

        Console.WriteLine("High earners, query syntax:");
        foreach (var e in highEarnersQuery)
        {
            Console.WriteLine($"{e.Name} - {e.Salary}");
        }

        Console.WriteLine("High earners, method syntax:");
        foreach (var e in highEarnersMethod)
        {
            Console.WriteLine($"{e.Name} - {e.Salary}");
        }

        var departmentSummaryQuery = from e in employees
                                      group e by e.Department into g
                                      select new { Department = g.Key, Count = g.Count(), AverageSalary = g.Average(x => x.Salary) };

        var departmentSummaryMethod = employees
            .GroupBy(e => e.Department)
            .Select(g => new { Department = g.Key, Count = g.Count(), AverageSalary = g.Average(x => x.Salary) });

        Console.WriteLine("Department summary, query syntax:");
        foreach (var d in departmentSummaryQuery)
        {
            Console.WriteLine($"{d.Department}: count {d.Count}, average {d.AverageSalary}");
        }

        Console.WriteLine("Department summary, method syntax:");
        foreach (var d in departmentSummaryMethod)
        {
            Console.WriteLine($"{d.Department}: count {d.Count}, average {d.AverageSalary}");
        }

        var currentYear = DateTime.Now.Year;

        var experienceQuery = from e in employees
                               select new { e.Name, Experience = currentYear - e.JoiningDate.Year };

        var experienceMethod = employees
            .Select(e => new { e.Name, Experience = currentYear - e.JoiningDate.Year });

        Console.WriteLine("Experience projection, query syntax:");
        foreach (var e in experienceQuery)
        {
            Console.WriteLine($"{e.Name}: {e.Experience} years");
        }

        Console.WriteLine("Experience projection, method syntax:");
        foreach (var e in experienceMethod)
        {
            Console.WriteLine($"{e.Name}: {e.Experience} years");
        }
    }
}
