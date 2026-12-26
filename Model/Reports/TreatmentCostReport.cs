namespace Model;

public sealed record TreatmentCostReport(string Department, int InvoiceCount, decimal BedCost, decimal TreatmentCost,
    decimal LabCost, decimal SurgeryCost, decimal Total, decimal InsuranceAmount,
    decimal PatientDue, decimal Outstanding);
