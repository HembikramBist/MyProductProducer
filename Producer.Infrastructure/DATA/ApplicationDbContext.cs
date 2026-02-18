using Microsoft.EntityFrameworkCore;
using Producer.Core.Entities;

namespace Producer.Infrastructure.DATA
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<RawMaterial> RawMaterials { get; set; }
        public DbSet<RawMaterialPurchase> RawMaterialPurchases { get; set; }
        public DbSet<Product> Products { get; set; }
        public  DbSet<Supplier> Suppliers { get; set; }
        public DbSet<ProductMaterial> ProductMaterials { get; set; }
        public DbSet<Production> Productions { get; set; }
        public DbSet<MaterialConsumption> MaterialConsumptions { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<Costumer> Costumers { get; set; }
        public DbSet<RawMaterialReturn> RawMaterialReturns { get; set; }
        public DbSet<SaleReturn> SaleReturns { get; set; }
      

        
    }
    
}
