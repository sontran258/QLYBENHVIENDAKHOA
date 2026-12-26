namespace DAL;

public sealed class BedRepository(DbSession db)
{
    public Task<IEnumerable<Bed>> TraCuuGiuongBenh(bool availableOnly = false, int? departmentId = null, string? q = null) => db.Rows<Bed>("""
        SELECT b.Id,b.WardId,b.Code,b.DailyRate,b.IsActive,w.DepartmentId,
            CAST(IIF(a.Id IS NULL,0,1) AS bit) Occupied
        FROM dbo.Beds b JOIN dbo.Wards w ON w.Id=b.WardId
        LEFT JOIN dbo.Admissions a ON a.BedId=b.Id AND a.DischargedAt IS NULL
        WHERE (@availableOnly=0 OR (a.Id IS NULL AND b.IsActive=1))
          AND (@departmentId IS NULL OR w.DepartmentId=@departmentId) AND (@q IS NULL OR CHARINDEX(@q,CONCAT_WS(N' ', b.Id,b.Code,w.Name) COLLATE Latin1_General_100_CI_AI)>0) ORDER BY b.Id
        """, new { availableOnly, departmentId, q });

    public Task<int> ThemGiuongBenh(CreateBedRequest data) =>
        db.Add("INSERT dbo.Beds(WardId,Code,DailyRate) OUTPUT inserted.Id VALUES(@WardId,@Code,@DailyRate)", data);

    public Task<int> CapNhatGiuongBenh(int id, bool isActive, decimal dailyRate, string? code) => db.Run("""
        UPDATE dbo.Beds WITH (UPDLOCK) SET IsActive=@isActive,DailyRate=@dailyRate, Code=COALESCE(@code,Code)
        WHERE Id=@id AND (@isActive=1 OR NOT EXISTS
          (SELECT 1 FROM dbo.Admissions WHERE BedId=@id AND DischargedAt IS NULL))
        """, new { id, isActive, dailyRate, code });

    public Task<int> XoaGiuongBenh(int id) => db.Run("""
        DELETE FROM dbo.Beds WHERE Id=@id AND NOT EXISTS(SELECT 1 FROM dbo.Admissions WHERE BedId=@id)
        """, new { id });
}
