using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.ComponentModel;
using System.Reflection;

namespace API;

internal sealed class TenChucNangTiengViet : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var method = context.MethodInfo;
        var group = method.DeclaringType?.GetCustomAttribute<DisplayNameAttribute>();
        if (group != null)
            operation.Tags = new List<OpenApiTag> { new() { Name = group.DisplayName } };

        operation.Summary = method.GetCustomAttribute<DisplayNameAttribute>()?.DisplayName ?? operation.Summary;
        operation.OperationId = method.Name;

        foreach (var parameter in operation.Parameters)
        {
            parameter.Description = parameter.Name switch
            {
                "q" => "Từ khóa tìm kiếm",
                "patientId" => "Mã bệnh nhân",
                "departmentId" => "Mã khoa",
                "surgeryId" => "Mã lịch phẫu thuật hoặc thủ thuật",
                "itemId" when context.ApiDescription.RelativePath?.Contains("lab-results") == true => "Mã kết quả xét nghiệm",
                "itemId" => "Mã lần điều trị",
                "active" => "Đang nằm viện (true) hoặc đã ra viện (false)",
                "paid" => "Đã thu tiền (true) hoặc chưa thu (false)",
                "role" => "Vai trò nhân viên (Doctor, Nurse, Caregiver, Accountant)",
                "from" => "Thời điểm bắt đầu",
                "to" => "Thời điểm kết thúc, không bao gồm mốc này",
                "id" => context.ApiDescription.RelativePath?.Split('/').ElementAtOrDefault(1) switch
                {
                    "admissions" => "Mã đợt nhập viện",
                    "patients" => "Mã bệnh nhân",
                    "departments" => "Mã khoa",
                    "wards" => "Mã phòng bệnh",
                    "beds" => "Mã giường bệnh",
                    "staff" => "Mã nhân viên",
                    "invoices" => "Mã hóa đơn",
                    _ => "Mã bản ghi"
                },
                _ => parameter.Description
            };
        }
    }
}
