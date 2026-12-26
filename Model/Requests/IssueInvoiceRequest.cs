using System.ComponentModel.DataAnnotations;

namespace Model;

public sealed record IssueInvoiceRequest([Range(1, int.MaxValue)] int AdmissionId);
