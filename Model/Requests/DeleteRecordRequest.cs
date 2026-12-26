using System.ComponentModel.DataAnnotations;

namespace Model;

public sealed record DeleteRecordRequest([Range(1, int.MaxValue)] int Revision, [Required, MaxLength(300)] string ChangeReason);
