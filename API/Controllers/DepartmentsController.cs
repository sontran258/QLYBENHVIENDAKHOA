using System.ComponentModel;
using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Authorize(Roles = Roles.Reception)]
[DisplayName("Khoa chuyên môn")]
public sealed class DepartmentsController(DepartmentService service) : HospitalController
{
    [DisplayName("Tra cứu khoa")]
    [HttpGet("departments")]
    public Task<IEnumerable<Department>> TraCuuKhoa(string? q) => service.TraCuuKhoa(q);

    [DisplayName("Thêm khoa")]
    [HttpPost("departments"), Authorize(Roles = Roles.Admin)]
    public async Task<CreatedId> ThemKhoa(NameRequest data) => new(await service.ThemKhoa(data));

    [DisplayName("Đổi tên khoa")]
    [HttpPut("departments/{id:int}"), Authorize(Roles = Roles.Admin)]
    public Task<int> DoiTenKhoa(int id, NameRequest data) => service.DoiTenKhoa(id, data);

    [DisplayName("Xóa khoa")]
    [HttpDelete("departments/{id:int}"), Authorize(Roles = Roles.Admin)]
    public Task<int> XoaKhoa(int id) => service.XoaKhoa(id);
}
