using System.ComponentModel.DataAnnotations;

namespace Model;

public sealed record UpdatePatientRequest([Required, MaxLength(120)] string FullName, DateTime BirthDate,
    [Required, MaxLength(20)] string Gender, [RegularExpression(@"[+0-9]{8,20}")] string? Phone,
    [RegularExpression(@"[A-Za-z0-9]{5,30}")] string? InsuranceNumber, [Range(0, 100)] int CoveragePercent);
