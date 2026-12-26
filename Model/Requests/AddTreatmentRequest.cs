using System.ComponentModel.DataAnnotations;

namespace Model;

public sealed record AddTreatmentRequest([Required, MaxLength(1500)] string Description, [Money] decimal Cost, bool Covered);
