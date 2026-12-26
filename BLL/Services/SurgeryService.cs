using DAL;
using static BLL.ServiceRules;

namespace BLL;

public sealed class SurgeryService(SurgeryRepository db, AdmissionAccessService access)
{
    public Task<IEnumerable<Surgery>> TraCuuLich(Account user, DateTimeOffset? from, DateTimeOffset? to, string? q)
    {
        var period = Period(from, to);
        return db.TraCuuLich(user, period.From, period.To, q);
    }

    public Task<int> SapXepLich(int id, ScheduleSurgeryRequest r, Account actor, int? itemId = null) => access.CapNhatDuLieuNoiTru(id, actor, async stay =>
    {
        var startsAt = r.StartsAt.UtcDateTime;
        var endsAt = r.EndsAt.UtcDateTime;
        if (startsAt < stay.AdmittedAt || startsAt >= endsAt || (endsAt - startsAt).TotalMilliseconds < 1)
            throw new HospitalException(400, "Giờ bắt đầu phải từ lúc nhập viện và trước giờ kết thúc.");
        if (itemId is int key)
        {
            await Changed(db.LuuLichTruocThayDoi(id, key, actor.Id, "Update"));
            return await Changed(db.CapNhatLich(id, key, r, actor.Id), "Trùng lịch hoặc lịch không còn chờ.");
        }
        return await Changed(db.DatLich(id, r, actor.Id), "Trùng lịch bác sĩ, phòng hoặc người bệnh.");
    });

    public Task<int> CapNhatTrangThaiLich(int id, int surgeryId, UpdateSurgeryRequest data, Account actor) =>
        access.CapNhatDuLieuNoiTru(id, actor, async _ =>
        {
            await Changed(db.LuuLichTruocThayDoi(id, surgeryId, actor.Id, data.Status));
            return await Changed(db.CapNhatTrangThaiLich(id, surgeryId, data.Status, actor.Id),
            "Không có lịch chờ phù hợp hoặc chưa đến giờ thực hiện.");
        });
}
