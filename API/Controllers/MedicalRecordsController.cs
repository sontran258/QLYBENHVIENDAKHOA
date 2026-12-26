using System.ComponentModel;
using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[DisplayName("Bệnh án điện tử")]
public sealed class MedicalRecordsController(MedicalRecordService service) : HospitalController
{
    [DisplayName("Xem chi tiết bệnh án")]
    [HttpGet(Stay + "record"), Authorize(Roles = Roles.Clinical)]
    public Task<PatientChart> XemChiTietBenhAn(int id) => service.XemBenhAn(id, Actor);

    [DisplayName("Cập nhật hoặc khôi phục bệnh án")]
    [HttpPut(Stay + "record"), Authorize(Roles = Roles.Doctor)]
    public async Task<SavedRevision> CapNhatHoacKhoiPhucBenhAn(int id, SaveRecordRequest request) =>
        new(await service.LuuBenhAn(id, request, Actor));

    [DisplayName("Xem lịch sử thay đổi bệnh án")]
    [HttpGet(Stay + "audit"), Authorize(Roles = "Admin,Doctor")]
    public Task<IEnumerable<RecordAudit>> XemLichSuThayDoiBenhAn(int id, string? q) => service.XemLichSuBenhAn(id, Actor, q);

    [DisplayName("Tìm kiếm bệnh án")]
    [HttpGet("medical-records"), Authorize(Roles = Roles.Clinical)]
    public Task<IEnumerable<RecordSummary>> TimKiemBenhAn(string? q) => service.TimKiemBenhAn(Actor, q);

    [DisplayName("Lập bệnh án")]
    [HttpPost(Stay + "record"), Authorize(Roles = Roles.Doctor)]
    public async Task<SavedRevision> LapBenhAn(int id, SaveRecordRequest request)
    {
        if (request.Revision != 0) throw new HospitalException(400, "Tạo mới yêu cầu revision bằng 0.");
        return new(await service.LuuBenhAn(id, request, Actor));
    }

    [DisplayName("Thu hồi bệnh án")]
    [HttpDelete(Stay + "record"), Authorize(Roles = Roles.Doctor)]
    public async Task<SavedRevision> ThuHoiBenhAn(int id, [FromBody] DeleteRecordRequest request) =>
        new(await service.ThuHoiBenhAn(id, request, Actor));

    [DisplayName("Xem lịch sử thay đổi dịch vụ")]
    [HttpGet(Stay + "changes"), Authorize(Roles = "Admin,Doctor")]
    public Task<IEnumerable<ChangeEntry>> XemLichSuThayDoiDichVu(int id, string? q) => service.XemLichSuDichVu(id, Actor, q);
}
