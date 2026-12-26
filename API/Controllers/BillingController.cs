using System.ComponentModel;
using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[DisplayName("Ra viện và viện phí")]
public sealed class BillingController(BillingService service) : HospitalController
{
    [DisplayName("Tạm tính viện phí")]
    [HttpGet(Stay + "fee-estimate"), Authorize(Roles = "Doctor,Patient")]
    public Task<FeeEstimate> TamTinhVienPhi(int id) => service.TamTinhVienPhi(id, Actor);

    [DisplayName("Xác nhận ra viện và lập hóa đơn")]
    [HttpPost(Stay + "discharge"), Authorize(Roles = Roles.Doctor)]
    public async Task<DischargeResult> XacNhanRaVienVaLapHoaDon(int id) => new(await service.XacNhanRaVien(id, Actor));

    [DisplayName("Tra cứu hóa đơn")]
    [HttpGet("invoices"), Authorize(Roles = "Accountant,Patient")]
    public Task<IEnumerable<Invoice>> TraCuuHoaDon(int? id, string? q, bool? paid) => service.TraCuuHoaDon(Actor, id, q, paid);

    [DisplayName("Xác nhận đã thu viện phí")]
    [HttpPost("invoices/{id:int}/pay"), Authorize(Roles = Roles.Accountant)]
    public Task<int> XacNhanDaThuVienPhi(int id) => service.XacNhanThuTien(id, Actor);

    [DisplayName("Lập lại hóa đơn")]
    [HttpPost("invoices"), Authorize(Roles = Roles.Accountant)]
    public async Task<CreatedId> LapLaiHoaDon(IssueInvoiceRequest data) => new(await service.LapLaiHoaDon(data.AdmissionId));

    [DisplayName("Điều chỉnh mức hưởng bảo hiểm y tế")]
    [HttpPut("invoices/{id:int}"), Authorize(Roles = Roles.Accountant)]
    public Task<int> DieuChinhMucHuongBaoHiemYTe(int id, UpdateInvoiceRequest data) => service.DieuChinhHoacHuyHoaDon(id, data, Actor);

    [DisplayName("Hủy hóa đơn chưa thanh toán")]
    [HttpDelete("invoices/{id:int}"), Authorize(Roles = Roles.Accountant)]
    public Task<int> HuyHoaDonChuaThanhToan(int id) => service.DieuChinhHoacHuyHoaDon(id, null, Actor);

    [DisplayName("Xem lịch sử điều chỉnh hóa đơn")]
    [HttpGet(Stay + "invoice-history"), Authorize(Roles = Roles.Finance)]
    public Task<IEnumerable<ChangeEntry>> XemLichSuDieuChinhHoaDon(int id) => service.LayLichSuHoaDon(id);
}
