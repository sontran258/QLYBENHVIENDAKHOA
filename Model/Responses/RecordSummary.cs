namespace Model;

public sealed record RecordSummary(int AdmissionId, int PatientId, string FullName, string Diagnosis, int Revision, DateTime ModifiedAt);
