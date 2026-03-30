using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Entities;
using SearchService.Dtos;
using SearchService.Models;

namespace SearchService.Controllers
{
    [Route("api/search")]
    public class SearchController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> SearchAsync([FromQuery] SearchParams searchParams)
        {
            var db = await DB.InitAsync("Search");
            var query = db.PagedSearch<Item>();

            query.Sort(b => b.Ascending(i => i.Make));

            if(!string.IsNullOrEmpty(searchParams.SearchTerm))
            {
                query.Match(Search.Full, searchParams.SearchTerm)
                    .SortByTextScore();
            }

            if(!string.IsNullOrEmpty(searchParams.Seller))
            {
                query.Match(i=>i.Seller == searchParams.Seller);
            }


            if (!string.IsNullOrEmpty(searchParams.Winner))
            {
                query.Match(i => i.Seller == searchParams.Winner);
            }

            switch (searchParams.FilterBy)
            {
                case "finished":
                    query.Match(i => i.AuctionEnd < DateTime.UtcNow);
                    break;

                case "endingSoon":
                    query.Match(i => i.AuctionEnd < DateTime.UtcNow.AddHours(6)
                                  && i.AuctionEnd > DateTime.UtcNow);
                    break;

                default:
                    query.Match(i => i.AuctionEnd > DateTime.UtcNow);
                    break;
            }

            switch (searchParams.OrderBy)
            {
                case "make":
                    query.Sort(b => b.Ascending(i => i.Make))
                         .Sort(b => b.Ascending(a => a.Model));
                    break;

                case "new":
                    query.Sort(b => b.Descending(i => i.CreatedAt));
                    break;

                default:
                    query.Sort(b => b.Ascending(i => i.AuctionEnd));
                    break;
            }

            query.PageNumber(searchParams.PageNumber);
            query.PageSize(searchParams.PageSize);

            var result = await query.ExecuteAsync();

            return Ok(new
            {
                results = result.Results,
                PageCount = result.PageCount,
                TotalCount = result.TotalCount
            });
        }
    }
}
