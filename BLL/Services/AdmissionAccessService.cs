using DAL;

namespace BLL;

public sealed class AdmissionAccessService(AdmissionRepository db, DbSession session)
{
    public async Task<Stay> KiemTraQuyenTruyCap(int id, Account actor, bool editing = false, bool audit = false)
    {
        var stay = await db.LayDotNhapVien(id) ?? throw new HospitalException(404, "Không tìm thấy đợt nhập viện.");
        bool allowed = actor.Role switch
        {
            Roles.Doctor => stay.DoctorId == actor.Id,
            "Nurse" or "Caregiver" => !audit && stay.DepartmentId == actor.DepartmentId && stay.DischargedAt is null,
            Roles.Patient => !editing && !audit && stay.PatientId == actor.PatientId,
            Roles.Admin => audit && !editing,
            _ => false
        };
        if (!allowed) throw new HospitalException(403, "Không được truy cập hồ sơ này.");
        if (editing && stay.DischargedAt != null) throw new HospitalException(409, "Đã ra viện, hồ sơ đã khóa.");
        return stay;
    }

    public Task<int> CapNhatDuLieuNoiTru(int id, Account actor, Func<Stay, Task<int>> action) =>
        session.Write(async () => await action(await KiemTraQuyenTruyCap(id, actor, editing: true)));
}
