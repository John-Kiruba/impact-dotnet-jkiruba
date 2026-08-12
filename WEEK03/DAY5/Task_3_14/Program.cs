using Task_3_14;

var employees = new List<Employee>
{
    new("Rahul", 52000m),
    new("Meera", 71000m),
    new("Vikram", 43000m),
    new("Ananya", 89000m),
    new("Suresh", 61000m),
    new("Priya", 39000m),
    new("Karan", 95000m),
    new("Divya", 47000m),
    new("Arjun", 68000m),
    new("Ishita", 55000m),
};

Console.WriteLine("=== Original order ===");
employees.ForEach(Console.WriteLine);

var bySalary = new List<Employee>(employees);
bySalary.Sort(); // uses Employee.CompareTo -> ascending by salary
Console.WriteLine("\n=== Sorted by salary (default Sort(), IComparable<Employee>) ===");
bySalary.ForEach(Console.WriteLine);

var byName = new List<Employee>(employees);
byName.Sort(new EmployeeNameComparer());
Console.WriteLine("\n=== Sorted by name (custom IComparer<Employee>) ===");
byName.ForEach(Console.WriteLine);
