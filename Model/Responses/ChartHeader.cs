namespace Model;

public sealed record ChartHeader(int Id, int PatientId, string FullName, DateTime BirthDate, string Gender,
    DateTime AdmittedAt, DateTime? DischargedAt, int DoctorId, string Doctor, string Ward, string Bed);
