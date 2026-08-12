namespace Task_3_14;

public class Employee : IComparable<Employee>
{
    public string Name { get; set; }
    public decimal Salary { get; set; }

    public Employee(string name, decimal salary)
    {
        Name = name;
        Salary = salary;
    }

    // Default ordering used by List<T>.Sort(): ascending by salary.
    public int CompareTo(Employee? other)
    {
        if (other is null) return 1;
        return Salary.CompareTo(other.Salary);
    }

    public override string ToString() => $"{Name,-10} Salary: {Salary,10:C}";
}
