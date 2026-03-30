using BidService.GrpcAuctionService;
using BidService.Models;
using static BidService.GrpcAuctionService.GrpcAuctionServices;

namespace BidService.GrpcClients
{
    public class GrpcAuctionClientImpl
    {
        private readonly GrpcAuctionServicesClient _client;

        public GrpcAuctionClientImpl(GrpcAuctionServicesClient client)
        {
            _client = client;
        }

        public async Task<Auction> GetAuctionByIdAsync(string auctionId)
        {
            var request = new GrpcGetAuctionRequest { Id = auctionId };
            var response = await _client.GetAuctionAsync(request);

            return new Auction
            {
                ID = response.Id,
                Seller = response.Seller,
                AuctionEnd = DateTime.Parse(response.AuctionEnd),
                ReservePrice = response.ReservePrice
            };
        }
    }
}
