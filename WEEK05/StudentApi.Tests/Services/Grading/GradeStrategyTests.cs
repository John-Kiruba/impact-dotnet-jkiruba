using StudentApi.Services.Grading;

namespace StudentApi.Tests.Services.Grading;

public class GradeStrategyTests
{
    [Theory]
    [InlineData(95, "A+")]
    [InlineData(85, "A")]
    [InlineData(75, "B")]
    [InlineData(65, "C")]
    [InlineData(55, "D")]
    [InlineData(30, "F")]
    public void PercentageGradeStrategy_Describe_ReturnsCorrectLetterGrade(int score, string expectedLetter)
    {
        var strategy = new PercentageGradeStrategy();

        var result = strategy.Describe(score);

        Assert.Contains(score.ToString(), result);
        Assert.Contains(expectedLetter, result);
    }

    [Theory]
    [InlineData(100, 4.00)]
    [InlineData(50, 2.00)]
    [InlineData(0, 0.00)]
    public void GpaGradeStrategy_Describe_MapsOnto4PointScale(int score, double expectedGpa)
    {
        var strategy = new GpaGradeStrategy();

        var result = strategy.Describe(score);

        Assert.Contains(expectedGpa.ToString("0.00"), result);
    }

    [Theory]
    [InlineData(GradeSystem.Percentage, typeof(PercentageGradeStrategy))]
    [InlineData(GradeSystem.Gpa, typeof(GpaGradeStrategy))]
    public void Factory_Create_SelectsExpectedStrategy(GradeSystem system, Type expectedType)
    {
        var strategy = GradeStrategyFactory.Create(system);

        Assert.IsType(expectedType, strategy);
    }
}
