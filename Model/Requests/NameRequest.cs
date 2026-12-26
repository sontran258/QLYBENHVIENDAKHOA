using System.ComponentModel.DataAnnotations;

namespace Model;

public sealed record NameRequest([Required, MaxLength(100)] string Name);
