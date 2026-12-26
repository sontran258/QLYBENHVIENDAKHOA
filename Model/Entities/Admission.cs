namespace Model;

public sealed record Admission(int Id, int PatientId, string FullName, int DoctorId, int BedId,
    int DepartmentId, DateTime AdmittedAt, DateTime? DischargedAt);
