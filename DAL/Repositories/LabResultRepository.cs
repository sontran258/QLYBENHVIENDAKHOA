namespace DAL;

public sealed class LabResultRepository(DbSession db)
{
    public Task<IEnumerable<LabResult>> TraCuuKetQuaXetNghiem(int id, string? q) => db.Rows<LabResult>("""
        SELECT Id,AdmissionId,TestName,Result,Cost,Covered,CreatedBy,CreatedAt FROM dbo.LabResults WHERE AdmissionId=@id AND (@q IS NULL OR CHARINDEX(@q,CONCAT_WS(N' ', Id,TestName,Result) COLLATE Latin1_General_100_CI_AI)>0) ORDER BY Id
        """, new { id, q });

    public Task<int> ThemKetQuaXetNghiem(int id, AddLabResultRequest r, int actor) => db.Add("""
        INSERT dbo.LabResults(AdmissionId,TestName,Result,Cost,Covered,CreatedBy)
        OUTPUT inserted.Id VALUES(@Id,@TestName,@Result,@Cost,@Covered,@Actor)
        """, new { id, actor, r.TestName, r.Result, r.Cost, r.Covered });

    public Task<int> LuuBanGhiTruocThayDoi(int id, int itemId, int actor, string action) => db.Run("""
        INSERT dbo.ChangeHistory(AdmissionId,Entity,EntityId,ActionName,ActorId,BeforeJson)
        SELECT t.AdmissionId,'LabResult',t.Id,@action,@actor,
            (SELECT h.* FROM dbo.LabResults h WHERE h.Id=t.Id FOR JSON PATH,INCLUDE_NULL_VALUES,WITHOUT_ARRAY_WRAPPER)
        FROM dbo.LabResults t WITH (UPDLOCK,HOLDLOCK)
        WHERE t.Id=@itemId AND t.AdmissionId=@id
        """, new { id, itemId, actor, action });

    public Task<int> SuaKetQuaXetNghiem(int id, int itemId, AddLabResultRequest r, int actor) => db.Run("""
        UPDATE dbo.LabResults SET TestName=@TestName,Result=@Result,Cost=@Cost,Covered=@Covered
        WHERE AdmissionId=@id AND Id=@itemId AND (CreatedBy=@actor OR
          EXISTS (SELECT 1 FROM dbo.Admissions WHERE Id=@id AND DoctorId=@actor))
        """, new { id, itemId, actor, r.TestName, r.Result, r.Cost, r.Covered });

    public Task<int> XoaKetQuaXetNghiem(int id, int itemId, int actor) => db.Run("""
        DELETE FROM dbo.LabResults WHERE AdmissionId=@id AND Id=@itemId AND
          (CreatedBy=@actor OR EXISTS (SELECT 1 FROM dbo.Admissions WHERE Id=@id AND DoctorId=@actor))
        """, new { id, itemId, actor });
}
