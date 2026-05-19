using System.ComponentModel.DataAnnotations;

namespace WebApplication4.DTOs;

public class ComponentDetailDto
{
    [Required]
    [MaxLength(10)]
    public string Code { get; set; } = null!;

    [Required]
    [MaxLength(300)]
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public ManufacturerDto Manufacturer { get; set; } = null!;
    public ComponentTypeDto Type { get; set; } = null!;
}
