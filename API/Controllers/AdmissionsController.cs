using System.ComponentModel;
using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[DisplayName("Nhập viện")]
public sealed class AdmissionsController(AdmissionService service) : HospitalController
{
    [DisplayName("Tra cứu đợt nhập viện")]
    [HttpGet("admissions"), Authorize(Roles = Roles.Reception + ",Patient")]
    public Task<IEnumerable<Admission>> TraCuuDotNhapVien(string? q, int? patientId, bool? active) => service.TraCuuDotNhapVien(Actor, patientId, q, active);

    [DisplayName("Xem lịch sử nhập viện của bệnh nhân")]
    [HttpGet("patients/{patientId:int}/admissions"), Authorize(Roles = Roles.Reception + ",Patient")]
    public Task<IEnumerable<Admission>> XemLichSuNhapVienCuaBenhNhan(int patientId) => service.TraCuuDotNhapVien(Actor, patientId);

    [DisplayName("Tiếp nhận bệnh nhân nhập viện")]
    [HttpPost("admissions"), Authorize(Roles = Roles.Admin)]
    public async Task<CreatedId> TiepNhanBenhNhanNhapVien(AdmitPatientRequest data) => new(await service.TiepNhanNhapVien(data, Actor));

    [DisplayName("Đổi bác sĩ hoặc giường bệnh")]
    [HttpPut("admissions/{id:int}"), Authorize(Roles = Roles.Admin)]
    public Task<int> DoiBacSiHoacGiuongBenh(int id, UpdateAdmissionRequest data) => service.SuaHoacHuyDotNhapVien(id, data);

    [DisplayName("Hủy đợt nhập viện")]
    [HttpDelete("admissions/{id:int}"), Authorize(Roles = Roles.Admin)]
    public Task<int> HuyDotNhapVien(int id) => service.SuaHoacHuyDotNhapVien(id, null);
}
