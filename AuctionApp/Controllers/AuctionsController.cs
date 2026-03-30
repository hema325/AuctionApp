using AuctionService.Data;
using AuctionService.Dtos;
using AuctionService.Entities;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Contracts;
using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace AuctionService.Controllers
{
    [Route("api/auctions")]
    public class AuctionsController: BaseController
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IPublishEndpoint _endpointPublisher;

        public AuctionsController(AppDbContext context, IMapper mapper, IPublishEndpoint endpointPublisher)
        {
            _context = context;
            _mapper = mapper;
            _endpointPublisher = endpointPublisher;
        }


        //public AuctionsController(AppDbContext context, IMapper mapper)
        //{
        //    _context = context;
        //    _mapper = mapper;
        //}

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateAsync(CreateAuctionDto dto)
        {
            var auction = _mapper.Map<Auction>(dto);

            auction.Seller = User.FindFirstValue(JwtRegisteredClaimNames.Name);

            _context.Auctions.Add(auction);

            var message = _mapper.Map<AuctionCreated>(auction);

            await _context.SaveChangesAsync();
            await _endpointPublisher.Publish(message);



            return CreatedAtAction("GetById", new { auction.Id }, auction.Id);
        }

        [HttpPut("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> UpdateAsync(Guid id, UpdateAuctionDto dto)
        {
            var auction = await _context.Auctions
                .Include(a => a.Item)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (auction == null)
                return NotFound();

            _mapper.Map(dto, auction);

            var message = _mapper.Map<AuctionUpdated>(auction);

            await _context.SaveChangesAsync();
            await _endpointPublisher.Publish(message);


            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var auction = await _context.Auctions
                .FirstOrDefaultAsync(a => a.Id == id);

            if (auction == null)
                return NotFound();


            var userName = User.FindFirstValue(JwtRegisteredClaimNames.Name);

            if (auction.Seller != userName)
                return BadRequest("Not your auction");

            _context.Auctions.Remove(auction);

            var message = new AuctionDeleted { Id = auction.Id.ToString() };

            await _context.SaveChangesAsync();
            await _endpointPublisher.Publish(message);

            return NoContent();
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var auction = await _context.Auctions
                .ProjectTo<AuctionDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (auction == null)
                return NotFound();

            return Ok(auction);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(string? startDate)
        {
            var query = _context.Auctions.AsQueryable();

            if(startDate != null)
            {
                query = query.Where(a => a.CreatedAt > DateTime.Parse(startDate).ToUniversalTime());
            }

            var auctions = await query
                .ProjectTo<AuctionDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            return Ok(auctions);
        }
    }
}
