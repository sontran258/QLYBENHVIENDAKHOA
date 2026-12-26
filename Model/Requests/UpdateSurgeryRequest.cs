using System.ComponentModel.DataAnnotations;

namespace Model;

public sealed record UpdateSurgeryRequest([Required, RegularExpression("Cancelled|Completed")] string Status);
