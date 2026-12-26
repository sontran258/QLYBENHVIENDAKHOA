using System.ComponentModel;
using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[DisplayName("Bệnh nhân")]
public sealed class PatientsController(PatientService service) : HospitalController
{
    [DisplayName("Đăng ký bệnh nhân")]
    [HttpPost("patients"), Authorize(Roles = Roles.Admin)]
    public async Task<CreatedId> DangKyBenhNhan(RegisterPatientRequest data) => new(await service.DangKyBenhNhan(data));

    [DisplayName("Tra cứu bệnh nhân")]
    [HttpGet("patients"), Authorize(Roles = Roles.Reception + ",Patient")]
    public Task<IEnumerable<Patient>> TraCuuBenhNhan(string? q) => service.TraCuuBenhNhan(Actor, q);

    [DisplayName("Cập nhật thông tin bệnh nhân")]
    [HttpPut("patients/{id:int}"), Authorize(Roles = Roles.Admin)]
    public Task<int> CapNhatThongTinBenhNhan(int id, UpdatePatientRequest data) => service.CapNhatBenhNhan(id, data);

    [DisplayName("Vô hiệu hóa tài khoản bệnh nhân")]
    [HttpDelete("patients/{id:int}"), Authorize(Roles = Roles.Admin)]
    public Task<int> VoHieuHoaTaiKhoanBenhNhan(int id) => service.VoHieuHoaBenhNhan(id);
}
