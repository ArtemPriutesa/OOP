using Microsoft.EntityFrameworkCore;
using P03_SalesDatabase.Data.Models;

namespace P03_SalesDatabase.Data
{
    public class SalesContext : DbContext
    {
        public SalesContext() { }

        public SalesContext(DbContextOptions options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Sale> Sales { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=SalesDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
                .Property(p => p.Name)
                .IsUnicode(true); 

            modelBuilder.Entity<Customer>()
                .Property(c => c.Name)
                .IsUnicode(true);

            modelBuilder.Entity<Customer>()
                .Property(c => c.Email)
                .IsUnicode(false); 

            modelBuilder.Entity<Store>()
                .Property(s => s.Name)
                .IsUnicode(true);
            //значення за замовчуванням
            modelBuilder.Entity<Product>()
                .Property(p => p.Description)
                .HasDefaultValue("No description"); 
            //значення за замовчуванням
            modelBuilder.Entity<Sale>()
                .Property(s => s.Date)
                .HasDefaultValueSql("GETDATE()"); 
                
        }
        
    }
}