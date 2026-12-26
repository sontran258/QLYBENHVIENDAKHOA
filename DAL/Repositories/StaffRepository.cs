namespace DAL;

public sealed class StaffRepository(DbSession db)
{
    public Task<IEnumerable<Doctor>> TraCuuBacSi(string? q) => db.Rows<Doctor>("""
        SELECT u.Id,u.FullName,d.DepartmentId FROM dbo.Doctors d JOIN dbo.Users u ON d.UserId=u.Id
        WHERE u.IsActive=1 AND (@q IS NULL OR CHARINDEX(@q,CONCAT_WS(N' ', u.Id,u.FullName) COLLATE Latin1_General_100_CI_AI)>0) ORDER BY u.FullName
        """, new { q });

    public Task<IEnumerable<Nurse>> TraCuuYTaVaDieuDuong(string? q) => db.Rows<Nurse>("""
        SELECT u.Id,u.FullName,u.Role,n.DepartmentId
        FROM dbo.Nurses n JOIN dbo.Users u ON u.Id=n.UserId
        WHERE u.IsActive=1 AND (@q IS NULL OR CHARINDEX(@q,CONCAT_WS(N' ', u.Id,u.FullName) COLLATE Latin1_General_100_CI_AI)>0) ORDER BY u.FullName
        """, new { q });

    public Task<IEnumerable<StaffMember>> TraCuuNhanVien(string? q, string? role) => db.Rows<StaffMember>("""
        SELECT u.Id,u.Username,u.FullName,u.Role,COALESCE(d.DepartmentId,n.DepartmentId) DepartmentId
        FROM dbo.Users u LEFT JOIN dbo.Doctors d ON d.UserId=u.Id LEFT JOIN dbo.Nurses n ON n.UserId=u.Id
        WHERE u.IsActive=1 AND u.Role NOT IN ('Patient','Admin') AND (@role IS NULL OR u.Role=@role)
          AND (@q IS NULL OR CHARINDEX(@q,CONCAT_WS(N' ', u.Id,u.FullName,u.Username,u.Role) COLLATE Latin1_General_100_CI_AI)>0) ORDER BY u.Id
        """, new { q, role });

    public Task<string?> KhoaVaLayVaiTro(int id) => db.One<string>("""
        SELECT Role FROM dbo.Users WITH (UPDLOCK,HOLDLOCK)
        WHERE Id=@id AND IsActive=1 AND Role NOT IN ('Admin','Patient')
        """, new { id });

    public Task<int> CapNhatNhanVien(int id, UpdateStaffRequest data) => db.Run("""
        UPDATE dbo.Users SET FullName=@FullName WHERE Id=@id;
        UPDATE dbo.Doctors SET DepartmentId=@DepartmentId WHERE UserId=@id
          AND (DepartmentId=@DepartmentId OR NOT EXISTS
          (SELECT 1 FROM dbo.Admissions WHERE DoctorId=@id AND DischargedAt IS NULL));
        UPDATE dbo.Nurses SET DepartmentId=@DepartmentId WHERE UserId=@id;
        """, new { id, data.FullName, data.DepartmentId });

    public Task<int> VoHieuHoaNhanVien(int id) => db.Run("""
        UPDATE dbo.Users SET IsActive=0 WHERE Id=@id
        AND NOT EXISTS (SELECT 1 FROM dbo.Admissions WHERE DoctorId=@id AND DischargedAt IS NULL)
        """, new { id });
}
