using System.ComponentModel;
using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[DisplayName("Phẫu thuật và thủ thuật")]
public sealed class SurgeriesController(SurgeryService service) : HospitalController
{
    [DisplayName("Tra cứu lịch phẫu thuật và thủ thuật")]
    [HttpGet("surgeries"), Authorize(Roles = Roles.Clinical)]
    public Task<IEnumerable<Surgery>> TraCuuLichPhauThuatVaThuThuat(DateTimeOffset? from, DateTimeOffset? to, string? q) =>
        service.TraCuuLich(Actor, from, to, q);

    [DisplayName("Đặt lịch phẫu thuật hoặc thủ thuật")]
    [HttpPost(Stay + "surgeries"), Authorize(Roles = Roles.Doctor)]
    public async Task<CreatedId> DatLichPhauThuatHoacThuThuat(int id, ScheduleSurgeryRequest request) => new(await service.SapXepLich(id, request, Actor));

    [DisplayName("Xác nhận hoàn thành hoặc hủy lịch")]
    [HttpPatch(Stay + "surgeries/{surgeryId:int}"), Authorize(Roles = Roles.Doctor)]
    public Task<int> XacNhanHoanThanhHoacHuyLich(int id, int surgeryId, UpdateSurgeryRequest request) =>
        service.CapNhatTrangThaiLich(id, surgeryId, request, Actor);

    [DisplayName("Cập nhật lịch và chi phí")]
    [HttpPut(Stay + "surgeries/{surgeryId:int}"), Authorize(Roles = Roles.Doctor)]
    public Task<int> CapNhatLichVaChiPhi(int id, int surgeryId, ScheduleSurgeryRequest request) =>
        service.SapXepLich(id, request, Actor, surgeryId);

    [DisplayName("Hủy lịch phẫu thuật hoặc thủ thuật")]
    [HttpDelete(Stay + "surgeries/{surgeryId:int}"), Authorize(Roles = Roles.Doctor)]
    public Task<int> HuyLichPhauThuatHoacThuThuat(int id, int surgeryId) =>
        service.CapNhatTrangThaiLich(id, surgeryId, new UpdateSurgeryRequest("Cancelled"), Actor);
}
