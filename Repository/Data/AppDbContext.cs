using Microsoft.EntityFrameworkCore;
using Data.Entities;

namespace Repository.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Store> Stores => Set<Store>();
        public DbSet<Purchase> Purchases => Set<Purchase>();
        public DbSet<PurchaseItem> PurchaseItems => Set<PurchaseItem>();
        public DbSet<Warranty> Warranties => Set<Warranty>();
        public DbSet<User> Users => Set<User>();
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Customer → Purchases (один ко многим)
            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Customer)
                .WithMany(c => c.Purchases)
                .HasForeignKey(p => p.CustomerId);
            
            // Store → Purchases (один ко многим)
            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Store)
                .WithMany(s => s.Purchases)
                .HasForeignKey(p => p.StoreId);
            
            // Purchase → PurchaseItems (один ко многим)
            modelBuilder.Entity<PurchaseItem>()
                .HasOne(pi => pi.Purchase)
                .WithMany(p => p.PurchaseItems)
                .HasForeignKey(pi => pi.PurchaseId);
            
            // Product → PurchaseItems (один ко многим)
            modelBuilder.Entity<PurchaseItem>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.PurchaseItems)
                .HasForeignKey(pi => pi.ProductId);
            
            // Manufacturer → Products (один ко многим)
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Manufacturer)
                .WithMany(m => m.Products)
                .HasForeignKey(p => p.ManufacturerId);
            
            // PurchaseItem → Warranty (один к одному)
            modelBuilder.Entity<Warranty>()
                .HasOne(w => w.PurchaseItem)
                .WithOne(pi => pi.Warranty)
                .HasForeignKey<Warranty>(w => w.PurchaseItemId);
        }
    }
}