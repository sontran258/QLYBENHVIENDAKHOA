namespace Model;

public sealed record Surgery(int Id, int AdmissionId, int DoctorId, string Kind, string Name, string Room,
    DateTime StartsAt, DateTime EndsAt, string Status, decimal Cost, bool Covered, int UpdatedBy, DateTime UpdatedAt);
