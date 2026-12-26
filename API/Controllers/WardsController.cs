using System.ComponentModel;
using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Authorize(Roles = Roles.Reception)]
[DisplayName("Phòng bệnh")]
public sealed class WardsController(WardService service) : HospitalController
{
    [DisplayName("Tra cứu phòng bệnh")]
    [HttpGet("wards")]
    public Task<IEnumerable<Ward>> TraCuuPhongBenh(string? q) => service.TraCuuPhongBenh(q);

    [DisplayName("Thêm phòng bệnh")]
    [HttpPost("wards"), Authorize(Roles = Roles.Admin)]
    public async Task<CreatedId> ThemPhongBenh(CreateWardRequest data) => new(await service.ThemPhongBenh(data));

    [DisplayName("Đổi tên phòng bệnh")]
    [HttpPut("wards/{id:int}"), Authorize(Roles = Roles.Admin)]
    public Task<int> DoiTenPhongBenh(int id, NameRequest data) => service.DoiTenPhongBenh(id, data);

    [DisplayName("Xóa phòng bệnh")]
    [HttpDelete("wards/{id:int}"), Authorize(Roles = Roles.Admin)]
    public Task<int> XoaPhongBenh(int id) => service.XoaPhongBenh(id);
}
