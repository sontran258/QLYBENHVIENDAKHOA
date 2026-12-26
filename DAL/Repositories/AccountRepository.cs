namespace DAL;

public sealed class AccountRepository(DbSession db)
{
    public Task<Account?> TimTaiKhoan(string username) => db.One<Account>("""
        SELECT u.Id,u.Username,u.PasswordHash,u.Role,u.PatientId,COALESCE(d.DepartmentId,n.DepartmentId) DepartmentId
        FROM dbo.Users u LEFT JOIN dbo.Doctors d ON d.UserId=u.Id LEFT JOIN dbo.Nurses n ON n.UserId=u.Id
        WHERE u.Username=@username AND u.IsActive=1
        """, new { username });

    public Task<int> DemTaiKhoan() => db.One<int>("SELECT COUNT(*) FROM dbo.Users WITH (UPDLOCK,HOLDLOCK)");

    public async Task<int> TaoTaiKhoan(string username, string hash, string name, string role,
        int? departmentId = null, int? patientId = null)
    {
        var id = await db.Add("""
            INSERT dbo.Users(Username,PasswordHash,FullName,Role,PatientId) OUTPUT inserted.Id
            VALUES(@username,@hash,@name,@role,@patientId)
            """, new { username, hash, name, role, patientId });
        if (role == "Doctor")
            await db.Run("INSERT dbo.Doctors(UserId,DepartmentId) VALUES(@id,@departmentId)", new { id, departmentId });
        if (role is "Nurse" or "Caregiver")
            await db.Run("INSERT dbo.Nurses(UserId,DepartmentId) VALUES(@id,@departmentId)", new { id, departmentId });
        return id;
    }
}
