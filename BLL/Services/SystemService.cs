using DAL;

namespace BLL;

public sealed class SystemService(SystemRepository db)
{
    public Task<int> KiemTraKetNoi() => db.LayPhienBanCoSoDuLieu();
}
