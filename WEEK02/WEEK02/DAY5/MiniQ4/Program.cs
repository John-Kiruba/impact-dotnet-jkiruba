public interface ITaxable
{
    decimal CalculateTax();
}

public abstract class Employee
{
    public string Name { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;

    public abstract decimal CalculateSalary();
}

public class FullTimeEmployee : Employee, ITaxable
{
    public decimal MonthlySalary { get; set; }

    public override decimal CalculateSalary()
    {
        return MonthlySalary;
    }

    public decimal CalculateTax()
    {
        return MonthlySalary * 0.10m;
    }
}

public class PartTimeEmployee : Employee
{
    public decimal HourlyRate { get; set; }
    public int HoursWorked { get; set; }

    public override decimal CalculateSalary()
    {
        return HourlyRate * HoursWorked;
    }
}

public class ContractEmployee : Employee
{
    public decimal ContractAmount { get; set; }

    public override decimal CalculateSalary()
    {
        return ContractAmount;
    }
}

public class Program
{
    public static void Main()
    {
        var employees = new List<Employee>
        {
            new FullTimeEmployee { Name = "Ravi", Department = "Engineering", MonthlySalary = 70000m },
            new FullTimeEmployee { Name = "Priya", Department = "Finance", MonthlySalary = 65000m },
            new PartTimeEmployee { Name = "Aman", Department = "Sales", HourlyRate = 300m, HoursWorked = 90 },
            new ContractEmployee { Name = "Sneha", Department = "Engineering", ContractAmount = 50000m }
        };

        decimal totalPayroll = 0;
        foreach (var employee in employees)
        {
            var salary = employee.CalculateSalary();
            totalPayroll += salary;
            Console.WriteLine($"{employee.Name} ({employee.GetType().Name}): {salary}");

            if (employee is ITaxable taxable)
            {
                Console.WriteLine($"  Tax: {taxable.CalculateTax()}");
            }
        }

        Console.WriteLine($"Total payroll: {totalPayroll}");

        var byDepartment = employees
            .GroupBy(e => e.Department)
            .Select(g => new { Department = g.Key, Total = g.Sum(e => e.CalculateSalary()) });

        Console.WriteLine("Payroll by department:");
        foreach (var d in byDepartment)
        {
            Console.WriteLine($"{d.Department}: {d.Total}");
        }
    }
}
