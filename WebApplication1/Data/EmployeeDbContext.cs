using Microsoft.EntityFrameworkCore;
using WebApplication1.Controllers;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options) { }
        public DbSet<EmployeeModel> Employees { get; set; }

        public DbSet<CountryModel> Country { get; set; }
        public DbSet<ProductModel> Products { get; set; }
        public DbSet<CartModel> Cart { get; set; }
        public DbSet<UserModel> Users { get; set; }
        public DbSet<LoginDto> Login { get; set; }
        public DbSet<BillingDetails> BillingDetails { get; set; }
    }
}