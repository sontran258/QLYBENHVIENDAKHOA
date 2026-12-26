namespace Model;

public sealed record LabResult(int Id, int AdmissionId, string TestName, string Result, decimal Cost, bool Covered, int CreatedBy, DateTime CreatedAt);
