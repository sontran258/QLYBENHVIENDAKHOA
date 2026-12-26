using System.ComponentModel.DataAnnotations;

namespace Model;

public sealed record CreateWardRequest([Range(1, int.MaxValue)] int DepartmentId, [Required, MaxLength(100)] string Name);
