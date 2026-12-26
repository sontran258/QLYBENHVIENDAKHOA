using System.ComponentModel;
using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[DisplayName("Kết quả xét nghiệm")]
public sealed class LabResultsController(LabResultService service) : HospitalController
{
    [DisplayName("Tra cứu kết quả xét nghiệm")]
    [HttpGet(Stay + "lab-results"), Authorize(Roles = Roles.Clinical)]
    public Task<IEnumerable<LabResult>> TraCuuKetQuaXetNghiem(int id, string? q) => service.TraCuuKetQuaXetNghiem(id, Actor, q);

    [DisplayName("Ghi kết quả xét nghiệm")]
    [HttpPost(Stay + "lab-results"), Authorize(Roles = "Doctor,Nurse")]
    public async Task<CreatedId> GhiKetQuaXetNghiem(int id, AddLabResultRequest request) => new(await service.GhiKetQuaXetNghiem(id, request, Actor));

    [DisplayName("Sửa kết quả xét nghiệm")]
    [HttpPut(Stay + "lab-results/{itemId:int}"), Authorize(Roles = "Doctor,Nurse")]
    public Task<int> SuaKetQuaXetNghiem(int id, int itemId, AddLabResultRequest request) => service.SuaHoacXoaKetQuaXetNghiem(id, itemId, request, Actor);

    [DisplayName("Xóa kết quả xét nghiệm")]
    [HttpDelete(Stay + "lab-results/{itemId:int}"), Authorize(Roles = "Doctor,Nurse")]
    public Task<int> XoaKetQuaXetNghiem(int id, int itemId) => service.SuaHoacXoaKetQuaXetNghiem(id, itemId, null, Actor);
}
