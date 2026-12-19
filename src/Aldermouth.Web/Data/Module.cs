namespace Aldermouth.Web.Data;

public class Module
{
    public int Id { get; set; }
    public required int StudyYearId { get; set; }
    public required string Name { get; set; }
    public required int CourseworkPercent { get; set; }

    /// <summary>Worked out rather than stored, so the two always add up to 100.</summary>
    public int ExamPercent => 100 - CourseworkPercent;
}
