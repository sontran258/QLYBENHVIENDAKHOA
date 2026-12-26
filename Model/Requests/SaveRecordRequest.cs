using System.ComponentModel.DataAnnotations;

namespace Model;

public sealed record SaveRecordRequest([Range(0, int.MaxValue - 1)] int Revision, [Required, MaxLength(2000)] string Symptoms,
    [Required, MaxLength(2000)] string Diagnosis, [Required, MaxLength(2000)] string TreatmentPlan,
    [MaxLength(2000)] string? Summary, [Required, MaxLength(300)] string ChangeReason);
