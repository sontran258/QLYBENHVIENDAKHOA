using System.ComponentModel.DataAnnotations;

namespace Model;

public sealed record CreateStaffRequest([Required, RegularExpression(@"[a-zA-Z0-9._-]{3,50}")] string Username,
    [Required, StringLength(128, MinimumLength = 12)] string Password, [Required, MaxLength(120)] string FullName,
    [Required, RegularExpression("Doctor|Nurse|Caregiver|Accountant")] string Role, int? DepartmentId);
