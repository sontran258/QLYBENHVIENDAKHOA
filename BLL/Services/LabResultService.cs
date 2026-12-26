using DAL;

namespace BLL;

public sealed class LabResultService(LabResultRepository db, AdmissionAccessService access)
{
    public async Task<IEnumerable<LabResult>> TraCuuKetQuaXetNghiem(int id, Account actor, string? q)
    {
        await access.KiemTraQuyenTruyCap(id, actor);
        return await db.TraCuuKetQuaXetNghiem(id, q);
    }

    public Task<int> GhiKetQuaXetNghiem(int id, AddLabResultRequest r, Account actor) => access.CapNhatDuLieuNoiTru(id, actor, _ =>
        db.ThemKetQuaXetNghiem(id, r, actor.Id));

    public Task<int> SuaHoacXoaKetQuaXetNghiem(int id, int itemId, AddLabResultRequest? data, Account actor) =>
        access.CapNhatDuLieuNoiTru(id, actor, async _ =>
        {
            await ServiceRules.Changed(db.LuuBanGhiTruocThayDoi(id, itemId, actor.Id, data == null ? "Delete" : "Update"));
            var count = data == null ? await db.XoaKetQuaXetNghiem(id, itemId, actor.Id) : await db.SuaKetQuaXetNghiem(id, itemId, data, actor.Id);
            if (count == 0) throw new HospitalException(403, "Chỉ người ghi hoặc bác sĩ phụ trách được thay đổi.");
            return count;
        });
}
