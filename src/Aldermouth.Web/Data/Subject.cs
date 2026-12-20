using System.ComponentModel.DataAnnotations;

namespace Aldermouth.Web.Data;

/// <summary>A group of courses taught in one place, such as "computing".</summary>
public class Subject
{
    [Key]
    public required string Id { get; set; }

    /// <summary>The number on its building on the town map.</summary>
    public required int Number { get; set; }

    public required string Name { get; set; }

    /// <summary>The code in the old address, as in dept.php?code=CSIS.</summary>
    public required string OldDepartmentCode { get; set; }
}
