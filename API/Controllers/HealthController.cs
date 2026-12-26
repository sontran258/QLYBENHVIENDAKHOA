using System.ComponentModel;
using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[DisplayName("Hệ thống")]
public sealed class HealthController(SystemService service) : HospitalController
{
    [DisplayName("Kiểm tra kết nối cơ sở dữ liệu")]
    [HttpGet("health"), AllowAnonymous]
    public async Task<HealthStatus> KiemTraKetNoiCoSoDuLieu() => new("ok", await service.KiemTraKetNoi());
}
