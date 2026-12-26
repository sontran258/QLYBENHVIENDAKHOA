using DAL;
using static BLL.ServiceRules;

namespace BLL;

public sealed class WardService(WardRepository db)
{
    public Task<IEnumerable<Ward>> TraCuuPhongBenh(string? q = null) => db.TraCuuPhongBenh(q: q);

    public Task<int> ThemPhongBenh(CreateWardRequest request) => db.ThemPhongBenh(request);

    public Task<int> DoiTenPhongBenh(int id, NameRequest data) => Changed(db.DoiTenPhongBenh(id, data.Name));

    public Task<int> XoaPhongBenh(int id) => Changed(db.XoaPhongBenh(id), "Không tồn tại hoặc đang được tham chiếu.");
}
