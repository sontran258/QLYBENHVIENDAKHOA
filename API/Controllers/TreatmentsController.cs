using System.ComponentModel;
using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[DisplayName("Điều trị và chăm sóc")]
public sealed class TreatmentsController(TreatmentService service) : HospitalController
{
    [DisplayName("Tra cứu quá trình điều trị")]
    [HttpGet(Stay + "treatments"), Authorize(Roles = Roles.Clinical)]
    public Task<IEnumerable<Treatment>> TraCuuQuaTrinhDieuTri(int id, string? q) => service.TraCuuDieuTri(id, Actor, q);

    [DisplayName("Ghi nhận điều trị và chăm sóc")]
    [HttpPost(Stay + "treatments"), Authorize(Roles = "Doctor,Nurse,Caregiver")]
    public async Task<CreatedId> GhiNhanDieuTriVaChamSoc(int id, AddTreatmentRequest request) =>
        new(await service.GhiNhanDieuTri(id, request, Actor));

    [DisplayName("Sửa thông tin điều trị")]
    [HttpPut(Stay + "treatments/{itemId:int}"), Authorize(Roles = "Doctor,Nurse,Caregiver")]
    public Task<int> SuaThongTinDieuTri(int id, int itemId, AddTreatmentRequest request) => service.SuaHoacXoaDieuTri(id, itemId, request, Actor);

    [DisplayName("Xóa thông tin điều trị")]
    [HttpDelete(Stay + "treatments/{itemId:int}"), Authorize(Roles = "Doctor,Nurse,Caregiver")]
    public Task<int> XoaThongTinDieuTri(int id, int itemId) => service.SuaHoacXoaDieuTri(id, itemId, null, Actor);
}
