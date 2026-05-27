using System;
using System.ComponentModel.DataAnnotations;

namespace backend.Models;

public class Deal
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = null!;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Amount { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }
}
