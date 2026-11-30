namespace StudentApi.Services.Grading;

// Strategy: one capability (turning a 0-100 score into a grade string),
// multiple interchangeable implementations selected per request.
public interface IGradeStrategy
{
    string Describe(int score);
}
