using System.ComponentModel.DataAnnotations;

namespace Model;

public sealed class MoneyAttribute() : ValidationAttribute("Chi phí phải là số nguyên từ 0 đến 1.000.000.000 VNĐ.")
{
    public override bool IsValid(object? value) =>
        value is decimal n && n >= 0 && n <= 1_000_000_000 && decimal.Truncate(n) == n;
}
