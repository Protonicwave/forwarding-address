using System.ComponentModel.DataAnnotations;

namespace Aldermouth.Web.Data;

/// <summary>A department as the old PHP site lists it.</summary>
public class OldDepartment
{
    [Key]
    public required string Code { get; set; }

    public required string Name { get; set; }

    /// <summary>Which part of the town it teaches in.</summary>
    public required string Site { get; set; }
}
