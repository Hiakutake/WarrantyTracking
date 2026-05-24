using Data.Entities;

namespace Repository.Interfaces
{
    public interface IWarrantyRepository
    {
        Task<IEnumerable<Warranty>> GetAllAsync();
        Task<Warranty?> GetByIdAsync(int id);
        Task<IEnumerable<Warranty>> GetByStatusAsync(string status);
        Task<IEnumerable<Warranty>> GetExpiringSoonAsync(int days);
        Task<Warranty> CreateAsync(Warranty warranty);
        Task UpdateAsync(Warranty warranty);
        Task DeleteAsync(int id);
    }
}