namespace Model;

public sealed record CurrentUser(int Id, string Username, string Role, int? PatientId, int? DepartmentId);
