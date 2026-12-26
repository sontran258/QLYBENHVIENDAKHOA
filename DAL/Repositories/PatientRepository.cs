namespace DAL;

public sealed class PatientRepository(DbSession db)
{
    public Task<int> ThemBenhNhan(PatientDetails data) => db.Add("""
        INSERT dbo.Patients(FullName,BirthDate,Gender,Phone,InsuranceNumber,CoveragePercent)
        OUTPUT inserted.Id VALUES(@FullName,@BirthDate,@Gender,@Phone,@InsuranceNumber,@CoveragePercent)
        """, data);

    public Task<IEnumerable<Patient>> TraCuuBenhNhan(Account user, string? q) => db.Rows<Patient>("""
        SELECT p.Id,p.FullName,p.BirthDate,p.Gender,p.Phone,p.InsuranceNumber,p.CoveragePercent
        FROM dbo.Patients p JOIN dbo.Users u ON u.PatientId=p.Id AND u.IsActive=1
        WHERE (@q IS NULL OR CHARINDEX(@q,CONCAT_WS(N' ', p.Id,p.FullName,p.Phone,p.InsuranceNumber) COLLATE Latin1_General_100_CI_AI)>0)
        AND (@Role='Admin' OR p.Id=@PatientId OR EXISTS (
            SELECT 1 FROM dbo.Admissions a JOIN dbo.Beds b ON a.BedId=b.Id JOIN dbo.Wards w ON w.Id=b.WardId
            WHERE a.PatientId=p.Id AND (a.DoctorId=@Id OR
            (@Role IN ('Nurse','Caregiver') AND w.DepartmentId=@DepartmentId AND a.DischargedAt IS NULL))))
        ORDER BY p.Id DESC
        """, new { user.Id, user.Role, user.DepartmentId, user.PatientId, q });

    public Task<int> CapNhatBenhNhan(int id, UpdatePatientRequest p) => db.Run("""
        UPDATE dbo.Users SET FullName=@FullName WHERE PatientId=@id AND IsActive=1;
        IF @@ROWCOUNT=1
            UPDATE dbo.Patients SET FullName=@FullName,BirthDate=@BirthDate,Gender=@Gender,Phone=@Phone,
            InsuranceNumber=NULLIF(@InsuranceNumber,''),CoveragePercent=@CoveragePercent WHERE Id=@id;
        """, new { id, p.FullName, p.BirthDate, p.Gender, p.Phone, p.InsuranceNumber, p.CoveragePercent });

    public Task<int> VoHieuHoaBenhNhan(int id) => db.Run("""
        UPDATE dbo.Users WITH (UPDLOCK) SET IsActive=0 WHERE PatientId=@id AND IsActive=1
        AND NOT EXISTS (SELECT 1 FROM dbo.Admissions a LEFT JOIN dbo.Invoices i ON i.AdmissionId=a.Id
            WHERE a.PatientId=@id AND (a.DischargedAt IS NULL OR i.PaidAt IS NULL))
        """, new { id });
}
