using System.ComponentModel.DataAnnotations;

namespace WebApplication4.DTOs;

public class PcGetByIdDto
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = null!;

    [Range(0.0, double.MaxValue)]
    public double Weight { get; set; }

    [Range(0, int.MaxValue)]
    public int Warranty { get; set; }

    public DateTime CreatedAt { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    public List<PcComponentItemDto> Components { get; set; } = new();
}
