using AuctionService.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionService.Data.Configs
{
    public class AuctionsConfig : IEntityTypeConfiguration<Auction>
    {
        public void Configure(EntityTypeBuilder<Auction> builder)
        {
            builder.HasOne(a => a.Item).WithOne(i => i.Auction).HasForeignKey<Item>(i => i.AuctionId);
        }
    }
}
