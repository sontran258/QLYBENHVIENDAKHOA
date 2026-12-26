namespace DAL;

public sealed class DepartmentRepository(DbSession db)
{
    public Task<IEnumerable<Department>> TraCuuKhoa(string? q) => db.Rows<Department>("""
        SELECT Id,Name FROM dbo.Departments
        WHERE (@q IS NULL OR CHARINDEX(@q,CONCAT_WS(N' ', Id,Name) COLLATE Latin1_General_100_CI_AI)>0) ORDER BY Id
        """, new { q });

    public Task<int> ThemKhoa(NameRequest data) =>
        db.Add("INSERT dbo.Departments(Name) OUTPUT inserted.Id VALUES(@Name)", data);

    public Task<int> DoiTenKhoa(int id, string name) =>
        db.Run("UPDATE dbo.Departments SET Name=@name WHERE Id=@id", new { id, name });

    public Task<int> XoaKhoa(int id) => db.Run("""
        DELETE FROM dbo.Departments WHERE Id=@id AND NOT EXISTS(SELECT 1 FROM dbo.Wards WHERE DepartmentId=@id) AND NOT EXISTS(SELECT 1 FROM dbo.Doctors WHERE DepartmentId=@id) AND NOT EXISTS(SELECT 1 FROM dbo.Nurses WHERE DepartmentId=@id)
        """, new { id });
}
