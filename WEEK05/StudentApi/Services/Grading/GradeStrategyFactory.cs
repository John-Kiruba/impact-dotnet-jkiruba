namespace StudentApi.Services.Grading;

// Factory: picks the IGradeStrategy implementation for a given request
// without the controller ever referencing a concrete strategy type - the
// pattern is swappable (add a new GradeSystem + strategy here) without
// touching StudentsController at all.
public static class GradeStrategyFactory
{
    public static IGradeStrategy Create(GradeSystem system) => system switch
    {
        GradeSystem.Gpa => new GpaGradeStrategy(),
        GradeSystem.Percentage => new PercentageGradeStrategy(),
        _ => throw new ArgumentOutOfRangeException(nameof(system), system, "Unknown grade system."),
    };
}
