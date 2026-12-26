namespace Model;

public sealed record MedicalRecord(int AdmissionId, string Symptoms, string Diagnosis, string TreatmentPlan,
    string? Summary, int Revision, int ModifiedBy, DateTime ModifiedAt, string ChangeReason);
