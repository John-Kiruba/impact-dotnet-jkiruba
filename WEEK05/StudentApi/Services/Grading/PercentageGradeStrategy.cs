namespace StudentApi.Services.Grading;

public class PercentageGradeStrategy : IGradeStrategy
{
    public string Describe(int score)
    {
        var letter = score switch
        {
            >= 90 => "A+",
            >= 80 => "A",
            >= 70 => "B",
            >= 60 => "C",
            >= 50 => "D",
            _ => "F",
        };

        return $"{score}% (Grade {letter})";
    }
}
