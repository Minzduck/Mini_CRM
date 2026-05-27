using System;
using System.ComponentModel.DataAnnotations;

namespace backend.Models;

public class Lead
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string CompanyName { get; set; } = null!;

    [MaxLength(100)]
    public string? ContactName { get; set; }

    [EmailAddress]
    [MaxLength(255)]
    public string? ContactEmail { get; set; }

    [Phone]
    [MaxLength(50)]
    public string? ContactPhone { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }
}
