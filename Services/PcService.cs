using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw7_s33742.Data;
using PJATK_APBD_Cw7_s33742.DTOs;
using PJATK_APBD_Cw7_s33742.Models;

namespace PJATK_APBD_Cw7_s33742.Services;
public class PcService : IPcService
{
    private readonly AppDbContext _context;

    public PcService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<IEnumerable<PCResponseDto>> GetAllPcsAsync()
    {
        return await _context.PCs
            .Select(pc => new PCResponseDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            })
            .ToListAsync();
    }
    public async Task<PCResponseDto> CreatePcAsync(PCCreateRequestDto request)
    {
        var pc = new PC
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock
        };
        _context.PCs.Add(pc);
        await _context.SaveChangesAsync();
        return new PCResponseDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }
    public async Task<bool> UpdatePcAsync(int id, PCCreateRequestDto request)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc == null) return false;

        pc.Name = request.Name;
        pc.Weight = request.Weight;
        pc.Warranty = request.Warranty;
        pc.CreatedAt = request.CreatedAt;
        pc.Stock = request.Stock;

        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<PCComponentDetailDto?> GetPcComponentsAsync(int id)
    {
        var pc = await _context.PCs
            .Include(p => p.PCComponents)
            .ThenInclude(pc => pc.Component)
            .ThenInclude(c => c.ComponentManufacturer)
            .Include(p => p.PCComponents)
            .ThenInclude(pc => pc.Component)
            .ThenInclude(c => c.ComponentType)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (pc == null) return null;
        return new PCComponentDetailDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PCComponents.Select(c => new ComponentAmountDto
            {
                Amount = c.Amount,
                Component = new ComponentInfoDto
                {
                    Code = c.Component.Code,
                    Name = c.Component.Name,
                    Description = c.Component.Description,
                    Manufacturer = new ManufacturerDto
                    {
                        Id = c.Component.ComponentManufacturer.Id,
                        Abbreviation = c.Component.ComponentManufacturer.Abbreviation,
                        FullName = c.Component.ComponentManufacturer.FullName,
                        FoundationDate = c.Component.ComponentManufacturer.FoundationDate
                    },
                    Type = new ComponentTypeDto
                    {
                        Id = c.Component.ComponentType.Id,
                        Abbreviation = c.Component.ComponentType.Abbreviation,
                        Name = c.Component.ComponentType.Name
                    }
                }
            }).ToList()
        };
    }
    public async Task<bool> DeletePcAsync(int id)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc == null) return false;

        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();
        return true;
    }
}