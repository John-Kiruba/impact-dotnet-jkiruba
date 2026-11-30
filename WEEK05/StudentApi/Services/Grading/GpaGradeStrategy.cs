namespace StudentApi.Services.Grading;

public class GpaGradeStrategy : IGradeStrategy
{
    public string Describe(int score)
    {
        // Simple linear mapping onto a 4.0 scale, clamped at both ends.
        var gpa = Math.Clamp(score / 25.0, 0.0, 4.0);
        return $"{gpa:0.00} GPA";
    }
}
