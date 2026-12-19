namespace Aldermouth.Web.Data;

public class StudyYear
{
    public int Id { get; set; }
    public required int CourseId { get; set; }
    public required int Number { get; set; }
    public required string Theme { get; set; }
    public List<Module> Modules { get; } = [];
}
