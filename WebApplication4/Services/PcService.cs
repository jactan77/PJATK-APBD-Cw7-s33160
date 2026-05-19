using Microsoft.EntityFrameworkCore;
using WebApplication4.Data;
using WebApplication4.DTOs;
using WebApplication4.Exceptions;
using WebApplication4.Models;

namespace WebApplication4.Services;

public class PcService(AppDbContext db) : IPcService
{
    public async Task<List<PcGetAllDto>> GetAllAsync()
    {
        return await db.Pcs.Select(p => new PcGetAllDto
        {
            Id = p.Id,
            Name = p.Name,
            Weight = p.Weight,
            Warranty = p.Warranty,
            CreatedAt = p.CreatedAt,
            Stock = p.Stock
        }).ToListAsync();
    }

    public async Task<PcGetByIdDto> GetByIdWithComponentsAsync(int id)
    {
        var pc = await db.Pcs
            .Include(p => p.PcComponents)
                .ThenInclude(pc => pc.Component)
                    .ThenInclude(c => c.Manufacturer)
            .Include(p => p.PcComponents)
                .ThenInclude(pc => pc.Component)
                    .ThenInclude(c => c.Type)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pc is null)
            throw new NotFoundException($"PC with id {id} was not found.");

        return new PcGetByIdDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PcComponents.Select(pc => new PcComponentItemDto
            {
                Amount = pc.Amount,
                Component = new ComponentDetailDto
                {
                    Code = pc.Component.Code,
                    Name = pc.Component.Name,
                    Description = pc.Component.Description,
                    Manufacturer = new ManufacturerDto
                    {
                        Id = pc.Component.Manufacturer.Id,
                        Abbreviation = pc.Component.Manufacturer.Abbreviation,
                        FullName = pc.Component.Manufacturer.FullName,
                        FoundationDate = pc.Component.Manufacturer.FoundationDate
                    },
                    Type = new ComponentTypeDto
                    {
                        Id = pc.Component.Type.Id,
                        Abbreviation = pc.Component.Type.Abbreviation,
                        Name = pc.Component.Type.Name
                    }
                }
            }).ToList()
        };
    }

    public async Task<PcGetAllDto> CreateAsync(PcCreateUpdateDto dto)
    {
        var pc = new Pc
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        db.Pcs.Add(pc);
        await db.SaveChangesAsync();

        return new PcGetAllDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task UpdateAsync(int id, PcCreateUpdateDto dto)
    {
        var pc = await db.Pcs.FindAsync(id);

        if (pc is null)
            throw new NotFoundException($"PC with id {id} was not found.");

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var pc = await db.Pcs.Include(p => p.PcComponents).FirstOrDefaultAsync(p => p.Id == id);

        if (pc is null)
            throw new NotFoundException($"PC with id {id} was not found.");

        db.PcComponents.RemoveRange(pc.PcComponents);
        db.Pcs.Remove(pc);
        await db.SaveChangesAsync();
    }
}
