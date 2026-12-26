using System.ComponentModel.DataAnnotations;

namespace Model;

public sealed record ScheduleSurgeryRequest([Required, RegularExpression("Surgery|Procedure")] string Kind,
    [Required, MaxLength(150)] string Name, [Required, MaxLength(60)] string Room,
    DateTimeOffset StartsAt, DateTimeOffset EndsAt, [Money] decimal Cost, bool Covered);
