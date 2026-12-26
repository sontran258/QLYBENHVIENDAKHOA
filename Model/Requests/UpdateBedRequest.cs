using System.ComponentModel.DataAnnotations;

namespace Model;

public sealed record UpdateBedRequest(bool IsActive, [Money] decimal DailyRate, [System.ComponentModel.DataAnnotations.StringLength(40, MinimumLength = 1)] string? Code = null);
