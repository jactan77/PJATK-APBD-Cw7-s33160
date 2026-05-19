using System.ComponentModel.DataAnnotations;

namespace WebApplication4.DTOs;

public class ComponentTypeDto
{
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    public string Abbreviation { get; set; } = null!;

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = null!;
}
