namespace Model;

public sealed record Patient(int Id, string FullName, DateTime BirthDate, string Gender, string? Phone,
    string? InsuranceNumber, int CoveragePercent);
