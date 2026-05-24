using Microsoft.EntityFrameworkCore;
using Data.Entities;
using Repository.Data;
using Repository.Interfaces;

namespace Repository.Implementations
{
    public class WarrantyRepository : IWarrantyRepository
    {
        private readonly AppDbContext _context;

        public WarrantyRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Warranty>> GetAllAsync()
        {
            return await _context.Warranties.ToListAsync();
        }

        public async Task<Warranty?> GetByIdAsync(int id)
        {
            return await _context.Warranties.FindAsync(id);
        }

        public async Task<IEnumerable<Warranty>> GetByStatusAsync(string status)
        {
            return await _context.Warranties
                .Where(w => w.Status == status)
                .ToListAsync();
        }

        public async Task<IEnumerable<Warranty>> GetExpiringSoonAsync(int days)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(days);
            return await _context.Warranties
                .Where(w => w.Status == "active" &&
                           w.StartDate.AddMonths(w.DurationMonths) <= cutoffDate)
                .ToListAsync();
        }

        public async Task<Warranty> CreateAsync(Warranty warranty)
        {
            _context.Warranties.Add(warranty);
            await _context.SaveChangesAsync();
            return warranty;
        }

        public async Task UpdateAsync(Warranty warranty)
        {
            _context.Entry(warranty).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var warranty = await _context.Warranties.FindAsync(id);
            if (warranty != null)
            {
                _context.Warranties.Remove(warranty);
                await _context.SaveChangesAsync();
            }
        }
    }
}