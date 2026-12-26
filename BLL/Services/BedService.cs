using DAL;
using static BLL.ServiceRules;

namespace BLL;

public sealed class BedService(BedRepository db)
{
    public Task<IEnumerable<Bed>> TraCuuGiuongBenh(string? q = null) => db.TraCuuGiuongBenh(q: q);

    public Task<IEnumerable<Bed>> TimGiuongTrong(int? departmentId) =>
        db.TraCuuGiuongBenh(availableOnly: true, departmentId: departmentId);

    public Task<int> ThemGiuongBenh(CreateBedRequest request) => db.ThemGiuongBenh(request);

    public Task<int> CapNhatGiuongBenh(int id, UpdateBedRequest data) => Changed(db.CapNhatGiuongBenh(id, data.IsActive, data.DailyRate, data.Code),
        "Giường không tồn tại hoặc đang có bệnh nhân.");

    public Task<int> XoaGiuongBenh(int id) => Changed(db.XoaGiuongBenh(id), "Không tồn tại hoặc đang được tham chiếu.");
}
