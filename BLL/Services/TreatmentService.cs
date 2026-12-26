using DAL;

namespace BLL;

public sealed class TreatmentService(TreatmentRepository db, AdmissionAccessService access)
{
    public async Task<IEnumerable<Treatment>> TraCuuDieuTri(int id, Account actor, string? q)
    {
        await access.KiemTraQuyenTruyCap(id, actor);
        return await db.TraCuuDieuTri(id, q);
    }

    public Task<int> GhiNhanDieuTri(int id, AddTreatmentRequest r, Account actor) => access.CapNhatDuLieuNoiTru(id, actor, _ =>
        db.ThemDieuTri(id, r, actor.Id));

    public Task<int> SuaHoacXoaDieuTri(int id, int itemId, AddTreatmentRequest? data, Account actor) =>
        access.CapNhatDuLieuNoiTru(id, actor, async _ =>
        {
            await ServiceRules.Changed(db.LuuBanGhiTruocThayDoi(id, itemId, actor.Id, data == null ? "Delete" : "Update"));
            var count = data == null ? await db.XoaDieuTri(id, itemId, actor.Id) : await db.SuaDieuTri(id, itemId, data, actor.Id);
            if (count == 0) throw new HospitalException(403, "Chỉ người ghi hoặc bác sĩ phụ trách được thay đổi.");
            return count;
        });
}
