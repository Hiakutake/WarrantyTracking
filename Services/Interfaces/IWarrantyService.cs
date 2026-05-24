using Services.DTOs;

namespace Services.Interfaces
{
    public interface IWarrantyService
    {
        Task<IEnumerable<WarrantyDto>> GetAllAsync();
        Task<WarrantyDto?> GetByIdAsync(int id);
        Task<IEnumerable<WarrantyDto>> GetByStatusAsync(string status);
        Task<IEnumerable<WarrantyDto>> GetExpiringSoonAsync(int days);
        Task<WarrantyDto> CreateAsync(CreateWarrantyDto dto);
        Task<WarrantyDto> UpdateAsync(int id, UpdateWarrantyDto dto);
        Task DeleteAsync(int id);
    }
}