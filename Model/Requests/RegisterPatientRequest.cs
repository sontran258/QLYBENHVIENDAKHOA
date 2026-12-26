using System.ComponentModel.DataAnnotations;

namespace Model;

public sealed record RegisterPatientRequest([Required, MaxLength(120)] string FullName, DateTime BirthDate,
    [Required, MaxLength(20)] string Gender, [RegularExpression(@"[+0-9]{8,20}")] string? Phone,
    [RegularExpression(@"[A-Za-z0-9]{5,30}")] string? InsuranceNumber, [Range(0, 100)] int CoveragePercent,
    [Required, RegularExpression(@"[a-zA-Z0-9._-]{3,50}")] string Username,
    [Required, StringLength(128, MinimumLength = 12)] string Password);
