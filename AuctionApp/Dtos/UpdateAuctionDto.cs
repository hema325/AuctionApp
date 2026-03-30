using AuctionService.Enums;

namespace AuctionService.Dtos
{
    public class UpdateAuctionDto
    {
        public int ReservePrice { get; set; }
        public DateTime AuctionEnd { get; set; }
        public Status Status { get; set; }

        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string Color { get; set; }
        public int Mileage { get; set; }
        public string ImageUrl { get; set; }
    }
}
