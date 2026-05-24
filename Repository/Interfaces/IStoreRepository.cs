using Data.Entities;

namespace Repository.Interfaces
{
    public interface IStoreRepository
    {
        Task<IEnumerable<Store>> GetAllAsync();
        Task<Store?> GetByIdAsync(int id);
        Task<Store> CreateAsync(Store store);
        Task UpdateAsync(Store store);
        Task DeleteAsync(int id);
    }
}