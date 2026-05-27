using System;

namespace backend.DTOs;

public class LeadDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Status { get; set; }
    public string? Source { get; set; }
    public DateTime CreatedAt { get; set; }
}
