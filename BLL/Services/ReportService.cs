using DAL;
using static BLL.ServiceRules;

namespace BLL;

public sealed class ReportService(ReportRepository db)
{
    public Task<IEnumerable<BedOccupancy>> BaoCaoCongSuatGiuong(string? q) => db.BaoCaoCongSuatGiuong(q);

    public Task<IEnumerable<TreatmentCostReport>> BaoCaoChiPhiDieuTri(DateTimeOffset? from, DateTimeOffset? to, string? q)
    {
        var period = Period(from, to);
        return db.BaoCaoChiPhiDieuTri(period.From, period.To, q);
    }
}
