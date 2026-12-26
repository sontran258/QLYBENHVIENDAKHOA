using DAL;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;

namespace BLL;

public sealed class DemoService(DbSession session, AccountRepository db, PatientRepository patients, IPasswordHasher<string> passwords)
{
    public Task<Dictionary<string, string>> TaoDuLieuMau() => session.Write(async () =>
    {
        if (await db.DemTaiKhoan() != 0) throw new HospitalException(409, "Đã có tài khoản. Không thay đổi mật khẩu.");
        var values = new Dictionary<string, string>();
        async Task<int> Create(string login, string role, string name, int? department = null, int? patient = null)
        {
            var password = Convert.ToHexString(RandomNumberGenerator.GetBytes(18));
            values[login + "Password"] = password;
            return await db.TaoTaiKhoan(login, passwords.HashPassword(login, password), name, role, department, patient);
        }
        await Create("admin", "Admin", "Quản trị thử nghiệm");
        var doctorId = await Create("bacsi", "Doctor", "Bác sĩ An", 1);
        await Create("yta", "Nurse", "Y tá Hòa", 1);
        await Create("dieuduong", "Caregiver", "Điều dưỡng Linh", 1);
        await Create("ketoan", "Accountant", "Kế toán Nam");
        int pid = await patients.ThemBenhNhan(new PatientDetails("Bệnh nhân mẫu", new DateTime(1998, 5, 10),
            "Nữ", null, "DEMO001", 80));
        await Create("benhnhan", "Patient", "Bệnh nhân mẫu", patient: pid);
        values["doctorId"] = doctorId.ToString();
        values["patientId"] = pid.ToString();
        return values;
    });
}
