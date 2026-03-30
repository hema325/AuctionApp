using AutoMapper;
using BidService.Dtos;
using BidService.GrpcClients;
using BidService.Models;
using Contracts;
using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Entities;

namespace BidService.Controllers
{
    [ApiController]
    [Route("api/bids")]
    public class BidsController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IPublishEndpoint _endpointPublisher;
        private readonly GrpcAuctionClientImpl _auctionClient;

        public BidsController(IMapper mapper, IPublishEndpoint endpointPublisher, GrpcAuctionClientImpl auctionClient)
        {
            _mapper = mapper;
            _endpointPublisher = endpointPublisher;
            _auctionClient = auctionClient;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> PlaceBidAsync(string auctionId, int amount)
        {
            var db = await DB.InitAsync("Bids");
            var auction = await db.Find<Auction>().OneAsync(auctionId);

            if (auction == null)
            {
                auction = await _auctionClient.GetAuctionByIdAsync(auctionId);
                await db.SaveAsync(auction);

                if(auction == null)
                {
                    return BadRequest("Cannot accept bids on this auction at this time");
                }
            }

            if (auction.Seller == User.Identity.Name)
            {
                return BadRequest("You cannot bid on your own auction");
            }

            var bid = new Bid
            {
                AuctionId = auctionId,
                Amount = amount,
                Bidder = User.Identity.Name,
                BidTime = DateTime.UtcNow,
            };

            if(auction.AuctionEnd < DateTime.UtcNow)
            {
                bid.BidStatus = BidStatus.Finished;
            }
            else
            {
                var highBid = await db.Find<Bid>()
                    .Match(b => b.AuctionId == auctionId)
                    .Sort(b => b.Descending(b => b.Amount))
                    .ExecuteFirstAsync();

                if (highBid != null && bid.Amount > highBid.Amount || highBid == null)
                {
                    bid.BidStatus = bid.Amount >= auction.ReservePrice ? BidStatus.Accepted : BidStatus.AcceptedBelowReserve;
                }

                if(highBid != null && bid.Amount <= highBid.Amount)
                {
                    bid.BidStatus = BidStatus.TooLow;
                }
            }

            await db.SaveAsync(bid);

            await _endpointPublisher.Publish(_mapper.Map<BidPlaced>(bid));

            return Ok(_mapper.Map<BidDto>(bid));
        }

        [HttpGet("{auctionId}")]
        public async Task<IActionResult> GetBidsForAuctionAsync(string auctionId)
        {
            var db = await DB.InitAsync("Bids");
            var bids = await db.Find<Bid>()
                .Match(b => b.AuctionId == auctionId)
                .Sort(b => b.Descending(b => b.BidTime))
                .ExecuteAsync();

            return Ok(_mapper.Map<BidDto[]>(bids));
        }

        [HttpGet("grpc/{auctionId}")]
        [Authorize]
        public async Task<IActionResult> TestGrpc(string auctionId)
        {
            return Ok(await _auctionClient.GetAuctionByIdAsync(auctionId));
        }
    }
}
