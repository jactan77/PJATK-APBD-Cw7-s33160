using System.ComponentModel.DataAnnotations;

namespace WebApplication4.DTOs;

public class ManufacturerDto
{
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    public string Abbreviation { get; set; } = null!;

    [Required]
    [MaxLength(300)]
    public string FullName { get; set; } = null!;

    public DateOnly FoundationDate { get; set; }
}
