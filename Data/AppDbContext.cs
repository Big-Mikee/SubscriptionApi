using Microsoft.EntityFrameworkCore;
using SubscriptionApi.Domain.Entities;

namespace SubscriptionApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt) { }

        public DbSet<Service> Services { get; set; }
        public DbSet<TokenRecord> Tokens { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }


    }
}
