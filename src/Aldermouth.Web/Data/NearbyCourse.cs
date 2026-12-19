namespace Aldermouth.Web.Data;

/// <summary>A link to a similar course, which may not have its own page yet.</summary>
public class NearbyCourse
{
    public int Id { get; set; }
    public required int CourseId { get; set; }
    public required string Slug { get; set; }
    public required string Name { get; set; }
    public required int LengthInYears { get; set; }
}
