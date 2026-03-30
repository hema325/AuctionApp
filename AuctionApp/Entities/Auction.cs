using AuctionService.Enums;

namespace AuctionService.Entities
{
    public class Auction: BaseEntity
    {
        public int ReservePrice { get; set; } = 0;
        public string Seller { get; set; }
        public string? Winner { get; set; }
        public int? SoldAmount { get; set; }
        public int? CurrenthighBid { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime AuctionEnd { get; set; }
        public Status Status { get; set; } = Status.Live;

        // nav props
        public Item Item { get; set; }
    }
}
