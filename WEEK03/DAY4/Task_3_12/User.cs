namespace Task_3_12;

public class User
{
    [MaxLength(10)]
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}
