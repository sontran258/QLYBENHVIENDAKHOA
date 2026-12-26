using System.ComponentModel.DataAnnotations;

namespace Model;

public sealed record CreateBedRequest([Range(1, int.MaxValue)] int WardId, [Required, MaxLength(40)] string Code, [Money] decimal DailyRate);
