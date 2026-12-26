namespace DAL;

public sealed class WardRepository(DbSession db)
{
    public Task<IEnumerable<Ward>> TraCuuPhongBenh(string? q) => db.Rows<Ward>("""
        SELECT Id,DepartmentId,Name FROM dbo.Wards
        WHERE (@q IS NULL OR CHARINDEX(@q,CONCAT_WS(N' ', Id,Name) COLLATE Latin1_General_100_CI_AI)>0) ORDER BY Id
        """, new { q });

    public Task<int> ThemPhongBenh(CreateWardRequest data) =>
        db.Add("INSERT dbo.Wards(DepartmentId,Name) OUTPUT inserted.Id VALUES(@DepartmentId,@Name)", data);

    public Task<int> DoiTenPhongBenh(int id, string name) =>
        db.Run("UPDATE dbo.Wards SET Name=@name WHERE Id=@id", new { id, name });

    public Task<int> XoaPhongBenh(int id) => db.Run("""
        DELETE FROM dbo.Wards WHERE Id=@id AND NOT EXISTS(SELECT 1 FROM dbo.Beds WHERE WardId=@id)
        """, new { id });
}
