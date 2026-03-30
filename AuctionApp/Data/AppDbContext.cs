using AuctionService.Entities;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace AuctionService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // entities configs
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            
            // inbox outbox configs
            //modelBuilder.AddInboxStateEntity();
            //modelBuilder.AddOutboxStateEntity();
            //modelBuilder.AddOutboxMessageEntity();
        }


        public DbSet<Auction> Auctions { get; private  set; }
        public DbSet<Item> Items { get; private set; }
    }
}
