using System.ComponentModel;
using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace API.Controllers;

[DisplayName("Tài khoản và đăng nhập")]
public sealed class AuthController(AccountService service) : HospitalController
{
    [DisplayName("Đăng nhập")]
    [HttpPost("auth/login"), AllowAnonymous, EnableRateLimiting("login")]
    public async Task<IActionResult> DangNhap(LoginRequest request)
    {
        var user = await service.DangNhap(request);
        var scheme = BearerTokenDefaults.AuthenticationScheme;
        var identity = new ClaimsIdentity(new Claim[] {
            new(ClaimTypes.Name,user.Username),new(ClaimTypes.NameIdentifier,user.Id.ToString()),
            new(ClaimTypes.Role,user.Role)
        }, scheme);
        return SignIn(new ClaimsPrincipal(identity), scheme);
    }

    [DisplayName("Xem tài khoản hiện tại")]
    [HttpGet("auth/me"), Authorize]
    public CurrentUser XemTaiKhoanHienTai() => new(Actor.Id, Actor.Username, Actor.Role, Actor.PatientId, Actor.DepartmentId);
}
