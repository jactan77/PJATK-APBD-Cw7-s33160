using System.ComponentModel.DataAnnotations;

namespace WebApplication4.DTOs;

public class PcComponentItemDto
{
    [Range(1, int.MaxValue)]
    public int Amount { get; set; }

    public ComponentDetailDto Component { get; set; } = null!;
}
