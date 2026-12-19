namespace Aldermouth.Web.Data;

/// <summary>Says that one course is similar to another.</summary>
public class NearbyCourse
{
    public int Id { get; set; }
    public required int CourseId { get; set; }
    public required int NearbyId { get; set; }
    public Course? Nearby { get; }
}
