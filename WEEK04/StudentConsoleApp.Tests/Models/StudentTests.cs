using StudentConsoleApp.Models;

namespace StudentConsoleApp.Tests.Models;

public class StudentTests
{
    [Theory]
    [InlineData(4)]
    [InlineData(101)]
    public void Age_OutOfRange_Throws(int age)
    {
        var student = new Student { Name = "Test", RollNumber = "R-1", Email = "t@example.com" };

        Assert.Throws<ArgumentOutOfRangeException>(() => student.Age = age);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(100)]
    [InlineData(16)]
    public void Age_WithinRange_IsAccepted(int age)
    {
        var student = new Student { Name = "Test", RollNumber = "R-1", Email = "t@example.com", Age = age };

        Assert.Equal(age, student.Age);
    }
}
