namespace DAL;

public sealed class BillingRepository(DbSession db)
{
    public Task<DateTime> LayThoiGianHienTai() => db.One<DateTime>("SELECT CAST(SYSUTCDATETIME() AS datetime2(3))");

    public Task<int> KiemTraDieuKienRaVien(int id) => db.One<int>("""
        SELECT COUNT(*) FROM dbo.MedicalRecords WHERE AdmissionId=@id AND IsDeleted=0 AND NULLIF(TRIM(Summary),'') IS NOT NULL
        AND NOT EXISTS (SELECT 1 FROM dbo.Surgeries WHERE AdmissionId=@id AND Status='Scheduled')
        """, new { id });

    public async Task<Charges> TongHopChiPhi(int id) => (await db.One<Charges>("""
        SELECT COALESCE(SUM(IIF(Kind=1,Cost,0)),0) Treatments,
               COALESCE(SUM(IIF(Kind=2,Cost,0)),0) Labs,
               COALESCE(SUM(IIF(Kind=3,Cost,0)),0) Surgeries,
               COALESCE(SUM(IIF(Covered=1,Cost,0)),0) Covered
        FROM (
            SELECT 1 Kind,Cost,Covered FROM dbo.Treatments WHERE AdmissionId=@id
            UNION ALL SELECT 2,Cost,Covered FROM dbo.LabResults WHERE AdmissionId=@id
            UNION ALL SELECT 3,Cost,Covered FROM dbo.Surgeries WHERE AdmissionId=@id AND Status='Completed'
        ) services
        """, new { id }))!;

    public async Task<int> KetThucDotDieuTri(Bill bill, int actor)
    {
        await db.Run("UPDATE dbo.Admissions SET DischargedAt=@IssuedAt,DischargedBy=@actor WHERE Id=@AdmissionId",
            new { bill.AdmissionId, bill.IssuedAt, actor });
        return await LapHoaDon(bill);
    }

    public Task<int> LapHoaDon(Bill bill) => db.Add("""
            INSERT dbo.Invoices(AdmissionId,IssuedAt,BedDays,BedCost,TreatmentCost,LabCost,SurgeryCost,EligibleCost,InsuranceAmount)
            OUTPUT inserted.Id VALUES(@AdmissionId,@IssuedAt,@BedDays,@BedCost,@TreatmentCost,@LabCost,@SurgeryCost,@EligibleCost,@InsuranceAmount)
            """, bill);

    public Task<IEnumerable<Invoice>> TraCuuHoaDon(int? patientId, int? id, string? q, bool? paid) => db.Rows<Invoice>("""
        SELECT i.Id,i.AdmissionId,i.IssuedAt,i.BedDays,i.BedCost,i.TreatmentCost,i.LabCost,i.SurgeryCost,
            i.EligibleCost,i.InsuranceAmount,i.Total,i.PatientDue,i.PaidAt,i.PaidBy,a.PatientId,p.FullName,COALESCE(i.CoveragePercent,a.CoveragePercent) CoveragePercent,a.InsuranceNumber,i.Note
        FROM dbo.Invoices i JOIN dbo.Admissions a ON a.Id=i.AdmissionId JOIN dbo.Patients p ON p.Id=a.PatientId
        WHERE (@patientId IS NULL OR a.PatientId=@patientId) AND (@id IS NULL OR i.Id=@id) AND (@q IS NULL OR CHARINDEX(@q,CONCAT_WS(N' ', i.Id,a.Id,p.FullName,a.InsuranceNumber,i.Note) COLLATE Latin1_General_100_CI_AI)>0)
        AND (@paid IS NULL OR (@paid=1 AND i.PaidAt IS NOT NULL) OR (@paid=0 AND i.PaidAt IS NULL))
        ORDER BY i.Id DESC
        """, new { patientId, id, q, paid });

    public Task<int> XacNhanThuTien(int id, int actor) => db.Run("""
        UPDATE dbo.Invoices SET PaidAt=SYSUTCDATETIME(),PaidBy=@actor WHERE Id=@id AND PaidAt IS NULL
        """, new { id, actor });

    public Task<int> LuuHoaDonTruocThayDoi(int id, int actor, string action) => db.Run("""
        INSERT dbo.ChangeHistory(AdmissionId,Entity,EntityId,ActionName,ActorId,BeforeJson)
        SELECT t.AdmissionId,'Invoice',t.Id,@action,@actor,
            (SELECT h.* FROM dbo.Invoices h WHERE h.Id=t.Id FOR JSON PATH,INCLUDE_NULL_VALUES,WITHOUT_ARRAY_WRAPPER)
        FROM dbo.Invoices t WITH (UPDLOCK,HOLDLOCK) WHERE t.Id=@id AND t.PaidAt IS NULL
        """, new { id, actor, action });

    public Task<int> DieuChinhHoaDon(int id, UpdateInvoiceRequest data) => db.Run("""
        UPDATE i SET CoveragePercent=@CoveragePercent,Note=@Note,
            InsuranceAmount=ROUND(i.EligibleCost*@CoveragePercent/100.0,0)
        FROM dbo.Invoices i JOIN dbo.Admissions a ON a.Id=i.AdmissionId
        WHERE i.Id=@id AND i.PaidAt IS NULL AND (@CoveragePercent=0 OR a.InsuranceNumber IS NOT NULL)
        """, new { id, data.CoveragePercent, data.Note });

    public Task<int> HuyHoaDon(int id) => db.Run("DELETE FROM dbo.Invoices WHERE Id=@id AND PaidAt IS NULL", new { id });

    public Task<IEnumerable<ChangeEntry>> LayLichSuHoaDon(int admissionId) => db.Rows<ChangeEntry>("""
        SELECT Id,Entity,EntityId,ActionName,ActorId,ChangedAt,BeforeJson FROM dbo.ChangeHistory
        WHERE Entity='Invoice' AND AdmissionId=@admissionId ORDER BY Id
        """, new { admissionId });
}
