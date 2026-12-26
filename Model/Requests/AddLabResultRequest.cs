using System.ComponentModel.DataAnnotations;

namespace Model;

public sealed record AddLabResultRequest([Required, MaxLength(120)] string TestName, [Required, MaxLength(1500)] string Result,
    [Money] decimal Cost, bool Covered);
