using System.ComponentModel.DataAnnotations;

namespace Model;

public sealed record UpdateInvoiceRequest([Range(0, 100)] int CoveragePercent, [Required, MaxLength(300)] string Note);
