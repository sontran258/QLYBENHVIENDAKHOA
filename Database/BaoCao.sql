-- Báo cáo tổng hợp trên SQL Server. Thời gian UTC, đơn vị VNĐ.
USE QLYBENHVIENDAKHOA;
GO
SET NOCOUNT ON;
DECLARE @Den datetime2=SYSUTCDATETIME();
DECLARE @Tu datetime2=DATEADD(day,-30,@Den);

-- Công suất hiện tại, bỏ qua giường ngừng phục vụ.
SELECT d.Name AS [Khoa],w.Name AS [Phòng],COUNT(b.Id) AS [Đang hoạt động],
    COUNT(a.Id) AS [Đã sử dụng],COUNT(b.Id)-COUNT(a.Id) AS [Còn trống],
    CAST(100.0*COUNT(a.Id)/NULLIF(COUNT(b.Id),0) AS decimal(5,2)) AS [Công suất %]
FROM dbo.Departments d JOIN dbo.Wards w ON w.DepartmentId=d.Id
LEFT JOIN dbo.Beds b ON b.WardId=w.Id AND b.IsActive=1
LEFT JOIN dbo.Admissions a ON a.BedId=b.Id AND a.DischargedAt IS NULL
GROUP BY d.Id,d.Name,w.Id,w.Name ORDER BY d.Id,w.Id;

-- Hóa đơn lập trong khoảng [@Tu, @Den).
SELECT d.Name AS [Khoa],COUNT(*) AS [Số hóa đơn],SUM(i.BedCost) AS [Giường],
    SUM(i.TreatmentCost) AS [Điều trị],SUM(i.LabCost) AS [Xét nghiệm],
    SUM(i.SurgeryCost) AS [Phẫu thuật và thủ thuật],SUM(i.Total) AS [Tổng],
    SUM(i.InsuranceAmount) AS [BHYT],SUM(i.PatientDue) AS [Bệnh nhân chịu],
    SUM(IIF(i.PaidAt IS NULL,i.PatientDue,0)) AS [Chưa thu]
FROM dbo.Invoices i JOIN dbo.Admissions a ON a.Id=i.AdmissionId
JOIN dbo.Beds b ON b.Id=a.BedId JOIN dbo.Wards w ON w.Id=b.WardId
JOIN dbo.Departments d ON d.Id=w.DepartmentId
WHERE i.IssuedAt>=@Tu AND i.IssuedAt<@Den
GROUP BY d.Id,d.Name ORDER BY d.Id;

