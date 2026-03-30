using AuctionService.Data;
using AuctionService.GrpcAuctionService;
using Grpc.Core;

namespace AuctionService.GrpcServices
{
    public class GrpcAuctionServicesImpl: GrpcAuctionServices.GrpcAuctionServicesBase
    {
        private readonly AppDbContext _dbContext;

        public GrpcAuctionServicesImpl(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public override async Task<GrpcGetAuctionResponse> GetAuction(GrpcGetAuctionRequest request, ServerCallContext context)
        {
            var auction = await _dbContext.Auctions.FindAsync(Guid.Parse(request.Id));

            if (auction == null)
                throw new RpcException(new Status(StatusCode.NotFound, "auction wasn't found"));

            return new GrpcGetAuctionResponse
            {
                Id = auction.Id.ToString(),
                Seller = auction.Seller,
                AuctionEnd = auction.AuctionEnd.ToString("o"),
                ReservePrice = auction.ReservePrice,
            };
        }
    }
}
