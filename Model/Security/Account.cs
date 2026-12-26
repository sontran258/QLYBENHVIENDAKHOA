namespace Model;

public sealed record Account(int Id, string Username, [property: System.Text.Json.Serialization.JsonIgnore] string PasswordHash, string Role, int? PatientId, int? DepartmentId);
