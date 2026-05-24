using Services.DTOs;

namespace Services.Interfaces
{
    public interface IPurchaseService
    {
        Task<IEnumerable<PurchaseDto>> GetAllAsync();
        Task<PurchaseDto?> GetByIdAsync(int id);
        Task<IEnumerable<PurchaseDto>> GetByCustomerIdAsync(int customerId);
        Task<PurchaseDto> CreateAsync(CreatePurchaseDto dto);
        Task DeleteAsync(int id);
    }
}