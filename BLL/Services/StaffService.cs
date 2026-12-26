using DAL;
using Microsoft.AspNetCore.Identity;

namespace BLL;

public sealed class StaffService(StaffRepository db, DbSession session, AccountRepository accounts, IPasswordHasher<string> passwords)
{
    public Task<int> ThemNhanVien(CreateStaffRequest s)
    {
        if (s.Role != "Accountant" && s.DepartmentId is not > 0)
            throw new HospitalException(400, "Nhân viên y tế cần có khoa.");
        var hash = passwords.HashPassword(s.Username, s.Password);
        return session.Write(() => accounts.TaoTaiKhoan(s.Username, hash, s.FullName, s.Role, s.DepartmentId));
    }

    public Task<IEnumerable<Doctor>> TraCuuBacSi(string? q) => db.TraCuuBacSi(q);

    public Task<IEnumerable<Nurse>> TraCuuYTaVaDieuDuong(string? q) => db.TraCuuYTaVaDieuDuong(q);

    public Task<IEnumerable<StaffMember>> TraCuuNhanVien(string? q, string? role) => db.TraCuuNhanVien(q, role);

    public Task<int> CapNhatNhanVien(int id, UpdateStaffRequest data) => session.Write(async () =>
    {
        var role = await db.KhoaVaLayVaiTro(id) ?? throw new HospitalException(404, "Không tìm thấy nhân viên.");
        if ((role == "Accountant") != (data.DepartmentId is null))
            throw new HospitalException(400, "Chỉ nhân viên y tế cần nhập mã khoa.");
        if (await db.CapNhatNhanVien(id, data) != (role == "Accountant" ? 1 : 2))
            throw new HospitalException(409, "Không thể đổi khoa khi đang phụ trách ca nội trú.");
        return 1;
    });

    public Task<int> VoHieuHoaNhanVien(int id) => session.Write(async () =>
    {
        if (await db.KhoaVaLayVaiTro(id) == null) throw new HospitalException(404, "Không tìm thấy nhân viên.");
        return await ServiceRules.Changed(db.VoHieuHoaNhanVien(id), "Bác sĩ còn bệnh nhân đang điều trị.");
    });
}
