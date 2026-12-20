using Microsoft.EntityFrameworkCore;

namespace Aldermouth.Web.Data;

[Index(nameof(Slug), IsUnique = true)]
public class Course
{
    public int Id { get; set; }

    /// <summary>The end of the course's address, such as "computer-science".</summary>
    public required string Slug { get; set; }

    /// <summary>The subject's id, such as "computing". It also decides which building the map marks.</summary>
    public required string Subject { get; set; }

    public required string Name { get; set; }
    public required string Award { get; set; }
    public required string Summary { get; set; }
    public required int LengthInYears { get; set; }
    public required string Starts { get; set; }
    public required string UcasCode { get; set; }
    public required string Building { get; set; }
    public required string EntryNote { get; set; }

    /// <summary>Words that search should find the course by, beyond its name and subject.</summary>
    public string SearchTerms { get; set; } = "";

    /// <summary>The first offer is the typical one, shown at the top of the page.</summary>
    public List<Offer> Offers { get; } = [];

    public List<StudyYear> StudyYears { get; } = [];
    public List<NearbyCourse> NearbyCourses { get; } = [];
}
