using Services.DTOs;

namespace Services.Interfaces
{
    public interface IStoreService
    {
        Task<IEnumerable<StoreDto>> GetAllAsync();
        Task<StoreDto?> GetByIdAsync(int id);
        Task<StoreDto> CreateAsync(CreateStoreDto dto);
    }
}