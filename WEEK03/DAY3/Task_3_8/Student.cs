namespace Task_3_8;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Course { get; set; } = string.Empty;

    public override string ToString() => $"Student[Id={Id}, Name={Name}, Course={Course}]";
}
