using System.ComponentModel;
using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[DisplayName("Báo cáo")]
public sealed class ReportsController(ReportService service) : HospitalController
{
    [DisplayName("Xem báo cáo công suất giường bệnh")]
    [HttpGet("reports/occupancy"), Authorize(Roles = Roles.Reception)]
    public Task<IEnumerable<BedOccupancy>> XemBaoCaoCongSuatGiuongBenh(string? q) => service.BaoCaoCongSuatGiuong(q);

    [DisplayName("Xem báo cáo chi phí điều trị")]
    [HttpGet("reports/costs"), Authorize(Roles = Roles.Finance)]
    public Task<IEnumerable<TreatmentCostReport>> XemBaoCaoChiPhiDieuTri(DateTimeOffset? from, DateTimeOffset? to, string? q) => service.BaoCaoChiPhiDieuTri(from, to, q);
}
