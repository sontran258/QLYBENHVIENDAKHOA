namespace Model;

public sealed record Stay(int Id, int PatientId, int DoctorId, int DepartmentId, DateTime AdmittedAt,
    DateTime? DischargedAt, decimal DailyRate, int CoveragePercent);
