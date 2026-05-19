using WebApplication4.DTOs;

namespace WebApplication4.Services;

public interface IPcService
{
    Task<List<PcGetAllDto>> GetAllAsync();
    Task<PcGetByIdDto> GetByIdWithComponentsAsync(int id);
    Task<PcGetAllDto> CreateAsync(PcCreateUpdateDto dto);
    Task UpdateAsync(int id, PcCreateUpdateDto dto);
    Task DeleteAsync(int id);
}
