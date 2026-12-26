namespace Model;

public sealed record StaffMember(int Id, string Username, string FullName, string Role, int? DepartmentId);
