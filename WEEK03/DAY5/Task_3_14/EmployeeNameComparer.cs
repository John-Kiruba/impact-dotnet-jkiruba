namespace Task_3_14;

// Custom comparer: an alternative ordering (by name) that doesn't require
// changing Employee's default CompareTo implementation.
public class EmployeeNameComparer : IComparer<Employee>
{
    public int Compare(Employee? x, Employee? y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null) return -1;
        if (y is null) return 1;
        return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
    }
}
