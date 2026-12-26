namespace DAL;

public sealed class AdmissionRepository(DbSession db)
{
    public Task<int> TiepNhanNhapVien(int patientId, int bedId, int doctorId, int actor) => db.One<int>("""
        INSERT dbo.Admissions(PatientId,BedId,DoctorId,DailyRate,InsuranceNumber,CoveragePercent,AdmittedBy)
        OUTPUT inserted.Id
        SELECT p.Id,b.Id,d.UserId,b.DailyRate,p.InsuranceNumber,p.CoveragePercent,@actor
        FROM dbo.Beds b WITH (UPDLOCK,HOLDLOCK) JOIN dbo.Wards w ON w.Id=b.WardId
        JOIN dbo.Doctors d ON d.DepartmentId=w.DepartmentId JOIN dbo.Users u ON u.Id=d.UserId
        CROSS JOIN dbo.Patients p JOIN dbo.Users pu WITH (HOLDLOCK) ON pu.PatientId=p.Id AND pu.IsActive=1
        WHERE p.Id=@patientId AND b.Id=@bedId AND b.IsActive=1 AND d.UserId=@doctorId AND u.IsActive=1
        """, new { patientId, bedId, doctorId, actor });

    public Task<IEnumerable<Admission>> TraCuuDotNhapVien(Account user, int? filterPatientId, string? q, bool? active) => db.Rows<Admission>("""
        SELECT a.Id,a.PatientId,p.FullName,a.DoctorId,a.BedId,w.DepartmentId,a.AdmittedAt,a.DischargedAt
        FROM dbo.Admissions a JOIN dbo.Patients p ON a.PatientId=p.Id
        JOIN dbo.Beds b ON a.BedId=b.Id JOIN dbo.Wards w ON w.Id=b.WardId
        WHERE (@q IS NULL OR CHARINDEX(@q,CONCAT_WS(N' ', a.Id,p.FullName,b.Code,w.Name) COLLATE Latin1_General_100_CI_AI)>0)
        AND (@active IS NULL OR (@active=1 AND a.DischargedAt IS NULL) OR (@active=0 AND a.DischargedAt IS NOT NULL))
        AND (@filterPatientId IS NULL OR a.PatientId=@filterPatientId) AND
        (@Role='Admin' OR a.PatientId=@PatientId OR a.DoctorId=@Id OR
        (@Role IN ('Nurse','Caregiver') AND w.DepartmentId=@DepartmentId AND a.DischargedAt IS NULL))
        ORDER BY a.Id DESC
        """, new { user.Id, user.PatientId, user.Role, user.DepartmentId, filterPatientId, q, active });

    public Task<Stay?> LayDotNhapVien(int id) => db.One<Stay>($"""
        SELECT a.Id,a.PatientId,a.DoctorId,w.DepartmentId,a.AdmittedAt,a.DischargedAt,a.DailyRate,a.CoveragePercent
        FROM dbo.Admissions a {(!db.InTransaction ? "" : "WITH (UPDLOCK,HOLDLOCK)")}
        JOIN dbo.Beds b ON b.Id=a.BedId JOIN dbo.Wards w ON w.Id=b.WardId WHERE a.Id=@id
        """, new { id });

    public Task<int> CapNhatDotNhapVien(int id, UpdateAdmissionRequest r) => db.Run("""
        UPDATE a SET BedId=b.Id, DoctorId=@DoctorId,DailyRate=IIF(b.Id=a.BedId,a.DailyRate,b.DailyRate)
        FROM dbo.Admissions a JOIN dbo.Beds b WITH (UPDLOCK,HOLDLOCK) ON b.Id=@BedId AND b.IsActive=1
        JOIN dbo.Wards w ON w.Id=b.WardId
        JOIN dbo.Doctors d ON d.DepartmentId=w.DepartmentId AND d.UserId=@DoctorId
        JOIN dbo.Users u ON u.Id=d.UserId AND u.IsActive=1
        WHERE a.Id=@id AND a.DischargedAt IS NULL
          AND NOT EXISTS (SELECT 1 FROM dbo.MedicalRecords WHERE AdmissionId=@id)
          AND NOT EXISTS (SELECT 1 FROM dbo.Treatments WHERE AdmissionId=@id)
          AND NOT EXISTS (SELECT 1 FROM dbo.LabResults WHERE AdmissionId=@id)
          AND NOT EXISTS (SELECT 1 FROM dbo.Surgeries WHERE AdmissionId=@id)
          AND NOT EXISTS (SELECT 1 FROM dbo.ChangeHistory WHERE AdmissionId=@id)
        """, new { id, r.DoctorId, r.BedId });

    public Task<int> HuyDotNhapVien(int id) => db.Run("""
        DELETE a FROM dbo.Admissions a WHERE a.Id=@id AND a.DischargedAt IS NULL
          AND NOT EXISTS (SELECT 1 FROM dbo.MedicalRecords WHERE AdmissionId=@id)
          AND NOT EXISTS (SELECT 1 FROM dbo.Treatments WHERE AdmissionId=@id)
          AND NOT EXISTS (SELECT 1 FROM dbo.LabResults WHERE AdmissionId=@id)
          AND NOT EXISTS (SELECT 1 FROM dbo.Surgeries WHERE AdmissionId=@id)
          AND NOT EXISTS (SELECT 1 FROM dbo.ChangeHistory WHERE AdmissionId=@id)
        """, new { id });
}
