using Microsoft.AspNetCore.Mvc;
using WebApplication4.DTOs;
using WebApplication4.Exceptions;
using WebApplication4.Services;

namespace WebApplication4.Controllers;

[ApiController]
[Route("api/pcs")]
public class PcsController(IPcService pcService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var result = await pcService.GetAllAsync();
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponseDto { StatusCode = 500, Message = ex.Message });
        }
    }

    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetByIdWithComponents(int id)
    {
        try
        {
            var result = await pcService.GetByIdWithComponentsAsync(id);
            return Ok(result);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new ErrorResponseDto { StatusCode = 404, Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponseDto { StatusCode = 500, Message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PcCreateUpdateDto dto)
    {
        try
        {
            var created = await pcService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetByIdWithComponents), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponseDto { StatusCode = 500, Message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] PcCreateUpdateDto dto)
    {
        try
        {
            await pcService.UpdateAsync(id, dto);
            return Ok();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new ErrorResponseDto { StatusCode = 404, Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponseDto { StatusCode = 500, Message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await pcService.DeleteAsync(id);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new ErrorResponseDto { StatusCode = 404, Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorResponseDto { StatusCode = 500, Message = ex.Message });
        }
    }
}
