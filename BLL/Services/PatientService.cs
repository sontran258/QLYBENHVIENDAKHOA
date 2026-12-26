using DAL;
using Microsoft.AspNetCore.Identity;

namespace BLL;

public sealed class PatientService(PatientRepository db, AccountRepository accounts, DbSession session, IPasswordHasher<string> passwords)
{
    public Task<int> DangKyBenhNhan(RegisterPatientRequest p)
    {
        if (p.BirthDate.Date > DateTime.UtcNow.Date || p.BirthDate.Year < 1900)
            throw new HospitalException(400, "Ngày sinh không hợp lệ.");
        if (p.CoveragePercent > 0 && string.IsNullOrWhiteSpace(p.InsuranceNumber))
            throw new HospitalException(400, "Cần số thẻ BHYT khi có mức hưởng.");
        var hash = passwords.HashPassword(p.Username, p.Password);
        return session.Write(async () =>
        {
            int id = await db.ThemBenhNhan(new PatientDetails(p.FullName, p.BirthDate, p.Gender, p.Phone,
                string.IsNullOrWhiteSpace(p.InsuranceNumber) ? null : p.InsuranceNumber, p.CoveragePercent));
            await accounts.TaoTaiKhoan(p.Username, hash, p.FullName, Roles.Patient, patientId: id);
            return id;
        });
    }

    public Task<IEnumerable<Patient>> TraCuuBenhNhan(Account actor, string? q) => db.TraCuuBenhNhan(actor, q);

    public Task<int> CapNhatBenhNhan(int id, UpdatePatientRequest p)
    {
        if (p.BirthDate.Year < 1900 || p.BirthDate.Date > DateTime.UtcNow.Date ||
            (p.CoveragePercent > 0 && string.IsNullOrWhiteSpace(p.InsuranceNumber)))
            throw new HospitalException(400, "Kiểm tra ngày sinh và thẻ BHYT.");
        return session.Write(async () =>
        {
            if (await db.CapNhatBenhNhan(id, p) != 2) throw new HospitalException(404, "Không tìm thấy bệnh nhân.");
            return 1;
        });
    }

    public Task<int> VoHieuHoaBenhNhan(int id) => ServiceRules.Changed(db.VoHieuHoaBenhNhan(id),
        "Không tìm thấy bệnh nhân hoặc còn đợt điều trị, viện phí chưa hoàn tất.");
}
