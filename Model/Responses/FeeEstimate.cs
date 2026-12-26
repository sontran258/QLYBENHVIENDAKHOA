namespace Model;

public sealed record FeeEstimate(int AdmissionId, DateTime AsOf, int BedDays, decimal BedCost, decimal TreatmentCost,
    decimal LabCost, decimal SurgeryCost, decimal EligibleCost, decimal InsuranceAmount, decimal Total, decimal PatientDue);
