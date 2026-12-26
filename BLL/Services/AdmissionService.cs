using DAL;
using static BLL.ServiceRules;

namespace BLL;

public sealed class AdmissionService(AdmissionRepository db, DbSession session)
{
    public Task<IEnumerable<Admission>> TraCuuDotNhapVien(Account actor, int? patientId = null, string? q = null, bool? active = null) => db.TraCuuDotNhapVien(actor, patientId, q, active);

    public Task<int> TiepNhanNhapVien(AdmitPatientRequest data, Account actor) => Changed(
        db.TiepNhanNhapVien(data.PatientId, data.BedId, data.DoctorId, actor.Id),
        "Kiểm tra bệnh nhân, trạng thái giường và khoa của bác sĩ.");

    public Task<int> SuaHoacHuyDotNhapVien(int id, UpdateAdmissionRequest? data) => session.Write(async () =>
    {
        var stay = await db.LayDotNhapVien(id) ?? throw new HospitalException(404, "Không tìm thấy đợt nhập viện.");
        if (stay.DischargedAt != null) throw new HospitalException(409, "Đã ra viện.");
        return await Changed(data == null ? db.HuyDotNhapVien(id) : db.CapNhatDotNhapVien(id, data),
            "Đợt nhập viện đã có dữ liệu lâm sàng hoặc giường và bác sĩ không phù hợp.");
    });
}
