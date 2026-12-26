using System.ComponentModel;
using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Authorize(Roles = Roles.Reception)]
[DisplayName("Giường bệnh")]
public sealed class BedsController(BedService service) : HospitalController
{
    [DisplayName("Tra cứu giường bệnh")]
    [HttpGet("beds")]
    public Task<IEnumerable<Bed>> TraCuuGiuongBenh(string? q) => service.TraCuuGiuongBenh(q);

    [DisplayName("Tìm giường trống theo khoa")]
    [HttpGet("beds/available")]
    public Task<IEnumerable<Bed>> TimGiuongTrongTheoKhoa(int? departmentId) => service.TimGiuongTrong(departmentId);

    [DisplayName("Thêm giường bệnh")]
    [HttpPost("beds"), Authorize(Roles = Roles.Admin)]
    public async Task<CreatedId> ThemGiuongBenh(CreateBedRequest data) => new(await service.ThemGiuongBenh(data));

    [DisplayName("Cập nhật thông tin giường bệnh")]
    [HttpPut("beds/{id:int}"), Authorize(Roles = Roles.Admin)]
    public Task<int> CapNhatThongTinGiuongBenh(int id, UpdateBedRequest data) => service.CapNhatGiuongBenh(id, data);

    [DisplayName("Xóa giường bệnh")]
    [HttpDelete("beds/{id:int}"), Authorize(Roles = Roles.Admin)]
    public Task<int> XoaGiuongBenh(int id) => service.XoaGiuongBenh(id);
}
