using BLL;
using System.Text.Json;

namespace API;

internal static class DemoEnvironment
{
    internal static async Task Create(DemoService accounts)
    {
        const string path = "Postman/Hospital.local.postman_environment.json";
        Directory.CreateDirectory("Postman");
        if (File.Exists(path))
        {
            Console.WriteLine($"Đã có {path}. Không ghi đè.");
            return;
        }
        var values = await accounts.TaoDuLieuMau();
        values["baseUrl"] = "http://localhost:5264";
        var environment = new
        {
            name = "Bệnh viện - Local",
            _postman_variable_scope = "environment",
            values = values.Select(kv => new
            {
                key = kv.Key,
                value = kv.Value,
                enabled = true,
                type = kv.Key.EndsWith("Password") ? "secret" : "default"
            })
        };
        await File.WriteAllTextAsync(path, JsonSerializer.Serialize(environment, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"Đã tạo 6 tài khoản thử và {path}. Không chia sẻ file này.");
    }
}
