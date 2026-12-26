namespace Model;

public sealed record Treatment(int Id, int AdmissionId, string Description, decimal Cost, bool Covered, int CreatedBy, DateTime CreatedAt);
