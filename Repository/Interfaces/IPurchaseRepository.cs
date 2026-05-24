using Data.Entities;

namespace Repository.Interfaces
{
    public interface IPurchaseRepository
    {
        Task<IEnumerable<Purchase>> GetAllAsync();
        Task<Purchase?> GetByIdAsync(int id);
        Task<IEnumerable<Purchase>> GetByCustomerIdAsync(int customerId);
        Task<Purchase> CreateAsync(Purchase purchase);
        Task DeleteAsync(int id);
    }
}