namespace Model;

public sealed record PatientDetails(string FullName, DateTime BirthDate, string Gender,
    string? Phone, string? InsuranceNumber, int CoveragePercent);
