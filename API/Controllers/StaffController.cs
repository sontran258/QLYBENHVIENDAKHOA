using System.ComponentModel;
using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[DisplayName("Nhân viên bệnh viện")]
public sealed class StaffController(StaffService service) : HospitalController
{
    [DisplayName("Thêm nhân viên")]
    [HttpPost("staff"), Authorize(Roles = Roles.Admin)]
    public async Task<CreatedId> ThemNhanVien(CreateStaffRequest data) => new(await service.ThemNhanVien(data));

    [DisplayName("Tra cứu bác sĩ")]
    [HttpGet("doctors"), Authorize(Roles = Roles.Reception)]
    public Task<IEnumerable<Doctor>> TraCuuBacSi(string? q) => service.TraCuuBacSi(q);

    [DisplayName("Tra cứu y tá và điều dưỡng")]
    [HttpGet("nurses"), Authorize(Roles = Roles.Reception)]
    public Task<IEnumerable<Nurse>> TraCuuYTaVaDieuDuong(string? q) => service.TraCuuYTaVaDieuDuong(q);

    [DisplayName("Tìm kiếm nhân viên")]
    [HttpGet("staff"), Authorize(Roles = Roles.Admin)]
    public Task<IEnumerable<StaffMember>> TimKiemNhanVien(string? q, string? role) => service.TraCuuNhanVien(q, role);

    [DisplayName("Cập nhật thông tin nhân viên")]
    [HttpPut("staff/{id:int}"), Authorize(Roles = Roles.Admin)]
    public Task<int> CapNhatThongTinNhanVien(int id, UpdateStaffRequest data) => service.CapNhatNhanVien(id, data);

    [DisplayName("Vô hiệu hóa tài khoản nhân viên")]
    [HttpDelete("staff/{id:int}"), Authorize(Roles = Roles.Admin)]
    public Task<int> VoHieuHoaTaiKhoanNhanVien(int id) => service.VoHieuHoaNhanVien(id);
}
