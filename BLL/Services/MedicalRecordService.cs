using DAL;
using static BLL.ServiceRules;

namespace BLL;

public sealed class MedicalRecordService(MedicalRecordRepository db, AdmissionAccessService access)
{
    public async Task<PatientChart> XemBenhAn(int id, Account actor)
    {
        await access.KiemTraQuyenTruyCap(id, actor);
        return await db.LayBenhAn(id);
    }

    public Task<int> LuuBenhAn(int id, SaveRecordRequest r, Account actor) => access.CapNhatDuLieuNoiTru(id, actor, async _ =>
    {
        await Changed(db.LuuBenhAn(id, r, actor.Id), "Phiên bản đã thay đổi. Hãy tải lại bệnh án.");
        return r.Revision + 1;
    });

    public async Task<IEnumerable<RecordAudit>> XemLichSuBenhAn(int id, Account actor, string? q)
    {
        await access.KiemTraQuyenTruyCap(id, actor, audit: true);
        return await db.LayLichSuBenhAn(id, q);
    }

    public Task<IEnumerable<RecordSummary>> TimKiemBenhAn(Account actor, string? q) => db.TimKiemBenhAn(actor, q);

    public Task<int> ThuHoiBenhAn(int id, DeleteRecordRequest r, Account actor) => access.CapNhatDuLieuNoiTru(id, actor, async _ =>
    {
        await Changed(db.ThuHoiBenhAn(id, r, actor.Id), "Bệnh án đã xóa hoặc phiên bản không khớp.");
        return r.Revision + 1;
    });

    public async Task<IEnumerable<ChangeEntry>> XemLichSuDichVu(int id, Account actor, string? q)
    {
        await access.KiemTraQuyenTruyCap(id, actor, audit: true);
        return await db.LayLichSuDichVu(id, q);
    }
}
