using DAL;
using static BLL.ServiceRules;

namespace BLL;

public sealed class BillingService(BillingRepository db, AdmissionAccessService access, AdmissionRepository admissions, DbSession session)
{
    public async Task<FeeEstimate> TamTinhVienPhi(int id, Account actor)
    {
        var stay = await access.KiemTraQuyenTruyCap(id, actor);
        if (stay.DischargedAt != null)
            throw new HospitalException(409, "Đã có hóa đơn chính thức cho đợt này.");
        var bill = await TinhVienPhi(stay);
        var total = bill.BedCost + bill.TreatmentCost + bill.LabCost + bill.SurgeryCost;
        return new FeeEstimate(id, bill.IssuedAt, bill.BedDays, bill.BedCost, bill.TreatmentCost,
            bill.LabCost, bill.SurgeryCost, bill.EligibleCost, bill.InsuranceAmount, total, total - bill.InsuranceAmount);
    }

    public Task<int> XacNhanRaVien(int id, Account actor) => access.CapNhatDuLieuNoiTru(id, actor, async stay =>
    {
        if (await db.KiemTraDieuKienRaVien(id) == 0)
            throw new HospitalException(409, "Cần bệnh án có tổng kết và không còn lịch chờ.");
        var bill = await TinhVienPhi(stay);
        return await db.KetThucDotDieuTri(bill, actor.Id);
    });

    private async Task<Bill> TinhVienPhi(Stay stay)
    {
        var now = await db.LayThoiGianHienTai();
        var days = Math.Max(1, (int)Math.Ceiling(((stay.DischargedAt ?? now) - stay.AdmittedAt).TotalDays));
        var charges = await db.TongHopChiPhi(stay.Id);
        var bed = days * stay.DailyRate;
        var eligible = bed + charges.Covered;
        var insurance = Math.Round(eligible * stay.CoveragePercent / 100m, 0, MidpointRounding.AwayFromZero);
        return new Bill(stay.Id, now, days, bed, charges.Treatments, charges.Labs, charges.Surgeries, eligible, insurance);
    }

    public Task<IEnumerable<Invoice>> TraCuuHoaDon(Account actor, int? id, string? q, bool? paid)
    {
        if (actor.Role == Roles.Accountant) return db.TraCuuHoaDon(null, id, q, paid);
        if (actor.Role == Roles.Patient && actor.PatientId != null) return db.TraCuuHoaDon(actor.PatientId, id, q, paid);
        throw new HospitalException(403, "Không được xem hóa đơn.");
    }

    public Task<int> XacNhanThuTien(int id, Account actor) => Changed(db.XacNhanThuTien(id, actor.Id), "Hóa đơn đã thu hoặc không tồn tại.");

    public Task<int> LapLaiHoaDon(int admissionId) => session.Write(async () =>
    {
        var stay = await admissions.LayDotNhapVien(admissionId) ?? throw new HospitalException(404, "Không tìm thấy đợt nhập viện.");
        if (stay.DischargedAt is null) throw new HospitalException(409, "Chưa ra viện.");
        return await db.LapHoaDon(await TinhVienPhi(stay));
    });

    public Task<int> DieuChinhHoacHuyHoaDon(int id, UpdateInvoiceRequest? data, Account actor) => session.Write(async () =>
    {
        await Changed(db.LuuHoaDonTruocThayDoi(id, actor.Id, data == null ? "Cancel" : "Update"), "Không có hóa đơn chưa thu phù hợp.");
        return await Changed(data == null ? db.HuyHoaDon(id) : db.DieuChinhHoaDon(id, data), "Kiểm tra thông tin BHYT.");
    });

    public Task<IEnumerable<ChangeEntry>> LayLichSuHoaDon(int admissionId) => db.LayLichSuHoaDon(admissionId);
}
