namespace DAL;

public sealed class TreatmentRepository(DbSession db)
{
    public Task<IEnumerable<Treatment>> TraCuuDieuTri(int id, string? q) => db.Rows<Treatment>("""
        SELECT Id,AdmissionId,Description,Cost,Covered,CreatedBy,CreatedAt FROM dbo.Treatments WHERE AdmissionId=@id AND (@q IS NULL OR CHARINDEX(@q,CONCAT_WS(N' ', Id,Description) COLLATE Latin1_General_100_CI_AI)>0) ORDER BY Id
        """, new { id, q });

    public Task<int> ThemDieuTri(int id, AddTreatmentRequest r, int actor) => db.Add("""
        INSERT dbo.Treatments(AdmissionId,Description,Cost,Covered,CreatedBy)
        OUTPUT inserted.Id VALUES(@Id,@Description,@Cost,@Covered,@Actor)
        """, new { id, actor, r.Description, r.Cost, r.Covered });

    public Task<int> LuuBanGhiTruocThayDoi(int id, int itemId, int actor, string action) => db.Run("""
        INSERT dbo.ChangeHistory(AdmissionId,Entity,EntityId,ActionName,ActorId,BeforeJson)
        SELECT t.AdmissionId,'Treatment',t.Id,@action,@actor,
            (SELECT h.* FROM dbo.Treatments h WHERE h.Id=t.Id FOR JSON PATH,INCLUDE_NULL_VALUES,WITHOUT_ARRAY_WRAPPER)
        FROM dbo.Treatments t WITH (UPDLOCK,HOLDLOCK)
        WHERE t.Id=@itemId AND t.AdmissionId=@id
        """, new { id, itemId, actor, action });

    public Task<int> SuaDieuTri(int id, int itemId, AddTreatmentRequest r, int actor) => db.Run("""
        UPDATE dbo.Treatments SET Description=@Description,Cost=@Cost,Covered=@Covered
        WHERE AdmissionId=@id AND Id=@itemId AND (CreatedBy=@actor OR
          EXISTS (SELECT 1 FROM dbo.Admissions WHERE Id=@id AND DoctorId=@actor))
        """, new { id, itemId, actor, r.Description, r.Cost, r.Covered });

    public Task<int> XoaDieuTri(int id, int itemId, int actor) => db.Run("""
        DELETE FROM dbo.Treatments WHERE AdmissionId=@id AND Id=@itemId AND
          (CreatedBy=@actor OR EXISTS (SELECT 1 FROM dbo.Admissions WHERE Id=@id AND DoctorId=@actor))
        """, new { id, itemId, actor });
}
