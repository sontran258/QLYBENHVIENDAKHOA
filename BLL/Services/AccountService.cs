using DAL;
using Microsoft.AspNetCore.Identity;

namespace BLL;

public sealed class AccountService(AccountRepository db, IPasswordHasher<string> passwords)
{
    public async Task<Account> DangNhap(LoginRequest login)
    {
        var user = await db.TimTaiKhoan(login.Username);
        if (user is null || passwords.VerifyHashedPassword(user.Username, user.PasswordHash, login.Password)
            == PasswordVerificationResult.Failed)
            throw new HospitalException(401, "Sai tài khoản hoặc mật khẩu.");
        return user;
    }

    public Task<Account?> LayTaiKhoanHienTai(string username) => db.TimTaiKhoan(username);
}
