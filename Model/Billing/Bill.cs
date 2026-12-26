namespace Model;

public sealed record Bill(int AdmissionId, DateTime IssuedAt, int BedDays, decimal BedCost,
    decimal TreatmentCost, decimal LabCost, decimal SurgeryCost, decimal EligibleCost, decimal InsuranceAmount);
