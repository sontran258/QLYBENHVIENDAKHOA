using System.ComponentModel.DataAnnotations;

namespace Model;

public sealed record UpdateStaffRequest([Required, MaxLength(120)] string FullName, [Range(1, int.MaxValue)] int? DepartmentId);
