using DAL;
using static BLL.ServiceRules;

namespace BLL;

public sealed class DepartmentService(DepartmentRepository db)
{
    public Task<IEnumerable<Department>> TraCuuKhoa(string? q = null) => db.TraCuuKhoa(q: q);

    public Task<int> ThemKhoa(NameRequest request) => db.ThemKhoa(request);

    public Task<int> DoiTenKhoa(int id, NameRequest data) => Changed(db.DoiTenKhoa(id, data.Name));

    public Task<int> XoaKhoa(int id) => Changed(db.XoaKhoa(id), "Không tồn tại hoặc đang được tham chiếu.");
}
