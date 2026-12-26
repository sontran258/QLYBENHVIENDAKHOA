namespace Model;

public sealed record Bed(int Id, int WardId, string Code, decimal DailyRate, bool IsActive, int DepartmentId, bool Occupied);
