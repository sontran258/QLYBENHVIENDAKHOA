namespace Model;

public sealed record Invoice(int Id, int AdmissionId, DateTime IssuedAt, int BedDays, decimal BedCost,
    decimal TreatmentCost, decimal LabCost, decimal SurgeryCost, decimal EligibleCost,
    decimal InsuranceAmount, decimal Total, decimal PatientDue, DateTime? PaidAt, int? PaidBy,
    int PatientId, string FullName, int CoveragePercent, string? InsuranceNumber, string? Note);
