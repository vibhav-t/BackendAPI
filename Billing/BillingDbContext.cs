using Microsoft.EntityFrameworkCore;
namespace BackendAPI.Billing;

public class BillingDbContext : DbContext
{
    public BillingDbContext(DbContextOptions<BillingDbContext> options) : base(options) { }

    public DbSet<Billing> Billings => Set<Billing>();
}

