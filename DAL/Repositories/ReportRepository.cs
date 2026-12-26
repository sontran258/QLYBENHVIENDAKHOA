namespace DAL;

public sealed class ReportRepository(DbSession db)
{
    public Task<IEnumerable<BedOccupancy>> BaoCaoCongSuatGiuong(string? q) => db.Rows<BedOccupancy>("""
        SELECT d.Name Department,w.Id WardId,w.Name Ward,COUNT(b.Id) ActiveBeds,COUNT(a.Id) OccupiedBeds,
            COUNT(b.Id)-COUNT(a.Id) AvailableBeds,
            CAST(100.0*COUNT(a.Id)/NULLIF(COUNT(b.Id),0) AS decimal(5,2)) OccupancyPercent
        FROM dbo.Departments d JOIN dbo.Wards w ON d.Id=w.DepartmentId
        LEFT JOIN dbo.Beds b ON b.WardId=w.Id AND b.IsActive=1
        LEFT JOIN dbo.Admissions a ON a.BedId=b.Id AND a.DischargedAt IS NULL
        WHERE (@q IS NULL OR CHARINDEX(@q,CONCAT_WS(N' ', d.Name,w.Name) COLLATE Latin1_General_100_CI_AI)>0) GROUP BY d.Name,w.Id,w.Name ORDER BY w.Id
        """, new { q });

    public Task<IEnumerable<TreatmentCostReport>> BaoCaoChiPhiDieuTri(DateTime from, DateTime to, string? q) => db.Rows<TreatmentCostReport>("""
        SELECT d.Name Department,COUNT(*) InvoiceCount,SUM(i.BedCost) BedCost,SUM(i.TreatmentCost) TreatmentCost,
            SUM(i.LabCost) LabCost,SUM(i.SurgeryCost) SurgeryCost,SUM(i.Total) Total,
            SUM(i.InsuranceAmount) InsuranceAmount,SUM(i.PatientDue) PatientDue,
            SUM(IIF(i.PaidAt IS NULL,i.PatientDue,0)) Outstanding
        FROM dbo.Invoices i JOIN dbo.Admissions a ON a.Id=i.AdmissionId JOIN dbo.Beds b ON b.Id=a.BedId
        JOIN dbo.Wards w ON w.Id=b.WardId JOIN dbo.Departments d ON d.Id=w.DepartmentId
        WHERE i.IssuedAt>=@from AND i.IssuedAt<@to AND (@q IS NULL OR CHARINDEX(@q,d.Name COLLATE Latin1_General_100_CI_AI)>0) GROUP BY d.Name ORDER BY d.Name
        """, new { from, to, q });
}
