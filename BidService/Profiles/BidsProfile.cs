using AutoMapper;
using BidService.Dtos;
using BidService.Models;
using Contracts;

namespace BidService.Profiles
{
    public class BidsProfile: Profile
    {
        public BidsProfile()
        {
            CreateMap<Bid, BidDto>();
            CreateMap<Bid, BidPlaced>();
        }
    }
}
