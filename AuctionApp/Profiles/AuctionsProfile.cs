using AuctionService.Dtos;
using AuctionService.Entities;
using AutoMapper;
using Contracts;

namespace AuctionService.Profiles
{
    public class AuctionsProfile: Profile
    {
        public AuctionsProfile()
        {
            CreateMap<CreateAuctionDto, Item>();
            CreateMap<CreateAuctionDto, Auction>()
                .ForMember(dest => dest.Item, opt => opt.MapFrom(src => src));

            CreateMap<UpdateAuctionDto, Item>();
            CreateMap<UpdateAuctionDto, Auction>()
                .ForMember(dest => dest.Item, opt => opt.MapFrom(src => src));

            CreateMap<Item, AuctionDto>();
            CreateMap<Auction, AuctionDto>()
                .IncludeMembers(src=>src.Item);

            CreateMap<Item, AuctionCreated>();
            CreateMap<Auction, AuctionCreated>()
                .IncludeMembers(src => src.Item);

            CreateMap<Item, AuctionUpdated>();
            CreateMap<Auction, AuctionUpdated>()
                .IncludeMembers(src => src.Item);
        }
    }
}
