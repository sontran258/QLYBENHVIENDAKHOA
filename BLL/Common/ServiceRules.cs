namespace BLL;

internal static class ServiceRules
{
    internal static async Task<int> Changed(Task<int> command, string? conflict = null)
    {
        var rows = await command;
        if (rows == 0) throw new HospitalException(conflict is null ? 404 : 409, conflict ?? "Không tìm thấy dữ liệu.");
        return rows;
    }

    internal static (DateTime From, DateTime To) Period(DateTimeOffset? from, DateTimeOffset? to)
    {
        var start = from?.UtcDateTime ?? DateTime.UtcNow.Date.AddDays(-30);
        var end = to?.UtcDateTime ?? DateTime.UtcNow.Date.AddDays(31);
        if (start.Year < 1753 || end <= start || (end - start).TotalDays > 366)
            throw new HospitalException(400, "Khoảng thời gian không hợp lệ hoặc vượt 366 ngày.");
        return (start, end);
    }
}
