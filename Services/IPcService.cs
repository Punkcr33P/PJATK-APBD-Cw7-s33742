using PJATK_APBD_Cw7_s33742.DTOs;

namespace PJATK_APBD_Cw7_s33742.Services;

public interface IPcService
{
    Task<IEnumerable<PCResponseDto>> GetAllPcsAsync();
    Task<PCComponentDetailDto?> GetPcComponentsAsync(int id);
    Task<PCResponseDto> CreatePcAsync(PCCreateRequestDto request);
    Task<bool> UpdatePcAsync(int id, PCCreateRequestDto request);
    Task<bool> DeletePcAsync(int id);
}