namespace Aldermouth.Web.Data;

/// <summary>What the course asks of people who took one kind of exam.</summary>
public class Offer
{
    public int Id { get; set; }
    public required int CourseId { get; set; }
    public required string Exam { get; set; }

    /// <summary>The name on the button, where "International Baccalaureate" is too long.</summary>
    public required string ShortExam { get; set; }

    public required string Grades { get; set; }
    public required string Note { get; set; }
}
