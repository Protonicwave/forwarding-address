using Microsoft.EntityFrameworkCore;

namespace Aldermouth.Web.Data;

/// <summary>
/// A course as the old PHP site stores it. This table belongs to the old site, and goes when that does.
/// A course has a row in Courses as well once it has moved to the new site.
/// </summary>
[Index(nameof(Slug), IsUnique = true)]
public class OldCourse
{
    /// <summary>The number in the old address, as in course.php?id=214.</summary>
    public int Id { get; set; }

    public required string Slug { get; set; }
    public required string DepartmentCode { get; set; }
    public required string Degree { get; set; }
    public required string Title { get; set; }
    public required int LengthInYears { get; set; }
    public required string Grades { get; set; }
    public string? RequiredSubject { get; set; }
    public required string Year1Units { get; set; }
    public required string Year2Units { get; set; }
    public required string Year3Units { get; set; }
    public string? Year4Units { get; set; }
    public required DateTime LastModified { get; set; }
}
