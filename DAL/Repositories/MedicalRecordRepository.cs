namespace DAL;

public sealed class MedicalRecordRepository(DbSession db)
{
    public async Task<PatientChart> LayBenhAn(int id)
    {
        using var result = await db.Multiple("""
            SELECT a.Id,a.PatientId,p.FullName,p.BirthDate,p.Gender,a.AdmittedAt,a.DischargedAt,
                a.DoctorId,u.FullName Doctor,w.Name Ward,b.Code Bed
            FROM dbo.Admissions a JOIN dbo.Patients p ON p.Id=a.PatientId JOIN dbo.Users u ON u.Id=a.DoctorId
            JOIN dbo.Beds b ON b.Id=a.BedId JOIN dbo.Wards w ON w.Id=b.WardId WHERE a.Id=@id;
            SELECT AdmissionId,Symptoms,Diagnosis,TreatmentPlan,Summary,Revision,ModifiedBy,ModifiedAt,ChangeReason
            FROM dbo.MedicalRecords WHERE AdmissionId=@id AND IsDeleted=0;
            SELECT Id,AdmissionId,Description,Cost,Covered,CreatedBy,CreatedAt FROM dbo.Treatments WHERE AdmissionId=@id ORDER BY Id;
            SELECT Id,AdmissionId,TestName,Result,Cost,Covered,CreatedBy,CreatedAt FROM dbo.LabResults WHERE AdmissionId=@id ORDER BY Id;
            SELECT Id,AdmissionId,DoctorId,Kind,Name,Room,StartsAt,EndsAt,Status,Cost,Covered,UpdatedBy,UpdatedAt FROM dbo.Surgeries WHERE AdmissionId=@id ORDER BY StartsAt;
            """, new { id });
        return new PatientChart(
            await result.ReadSingleAsync<ChartHeader>(),
            await result.ReadSingleOrDefaultAsync<MedicalRecord>(),
            await result.ReadAsync<Treatment>(),
            await result.ReadAsync<LabResult>(),
            await result.ReadAsync<Surgery>());
    }

    public Task<int> LuuBenhAn(int id, SaveRecordRequest r, int actor) => db.Run("""
        IF @Revision=0
            INSERT dbo.MedicalRecords(AdmissionId,Symptoms,Diagnosis,TreatmentPlan,Summary,ModifiedBy,ChangeReason)
            VALUES(@Id,@Symptoms,@Diagnosis,@TreatmentPlan,@Summary,@Actor,@ChangeReason);
        ELSE
            UPDATE dbo.MedicalRecords SET IsDeleted=0,Symptoms=@Symptoms, Diagnosis=@Diagnosis,TreatmentPlan=@TreatmentPlan,
                Summary=@Summary,Revision=Revision+1,ModifiedBy=@Actor,ModifiedAt=SYSUTCDATETIME(),ChangeReason=@ChangeReason
            WHERE AdmissionId=@Id AND Revision=@Revision;
        """, new { id, actor, r.Revision, r.Symptoms, r.Diagnosis, r.TreatmentPlan, r.Summary, r.ChangeReason });

    public Task<IEnumerable<RecordAudit>> LayLichSuBenhAn(int id, string? q) => db.Rows<RecordAudit>("""
        SELECT Revision,ActorId,ChangedAt,Reason,BeforeJson,AfterJson FROM dbo.RecordAudit
        WHERE AdmissionId=@id AND (@q IS NULL OR CHARINDEX(@q,CONCAT_WS(N' ', Revision,Reason,ActorId) COLLATE Latin1_General_100_CI_AI)>0) ORDER BY Revision
        """, new { id, q });

    public Task<int> ThuHoiBenhAn(int id, DeleteRecordRequest r, int actor) => db.Run("""
        UPDATE dbo.MedicalRecords SET IsDeleted=1,Revision=Revision+1,ModifiedAt=SYSUTCDATETIME(),
            ModifiedBy=@actor,ChangeReason=@ChangeReason
        WHERE AdmissionId=@id AND Revision=@Revision AND IsDeleted=0
        """, new { id, actor, r.ChangeReason, r.Revision });

    public Task<IEnumerable<RecordSummary>> TimKiemBenhAn(Account user, string? q) => db.Rows<RecordSummary>("""
        SELECT a.Id AdmissionId,p.Id PatientId,p.FullName,r.Diagnosis,r.Revision,r.ModifiedAt
        FROM dbo.MedicalRecords r JOIN dbo.Admissions a ON a.Id=r.AdmissionId
        JOIN dbo.Patients p ON p.Id=a.PatientId JOIN dbo.Beds b ON b.Id=a.BedId JOIN dbo.Wards w ON w.Id=b.WardId
        WHERE r.IsDeleted=0 AND (@q IS NULL OR CHARINDEX(@q,CONCAT_WS(N' ', a.Id,p.FullName,r.Diagnosis,r.Symptoms) COLLATE Latin1_General_100_CI_AI)>0)
        AND (a.DoctorId=@Id OR a.PatientId=@PatientId OR
            (@Role IN ('Nurse','Caregiver') AND w.DepartmentId=@DepartmentId AND a.DischargedAt IS NULL))
        ORDER BY r.ModifiedAt DESC
        """, new { user.Id, user.PatientId, user.Role, user.DepartmentId, q });

    public Task<IEnumerable<ChangeEntry>> LayLichSuDichVu(int id, string? q) => db.Rows<ChangeEntry>("""
        SELECT Id,Entity,EntityId,ActionName,ActorId,ChangedAt,BeforeJson
        FROM dbo.ChangeHistory WHERE AdmissionId=@id AND Entity<>'Invoice'
        AND (@q IS NULL OR CHARINDEX(@q,CONCAT_WS(N' ', Entity,EntityId,ActionName,ActorId) COLLATE Latin1_General_100_CI_AI)>0) ORDER BY Id
        """, new { id, q });
}
