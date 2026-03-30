using Microsoft.AspNetCore.WebUtilities;
using MongoDB.Entities;
using SearchService.Models;

namespace SearchService.HttpClients
{
    public class AuctionServiceHttpClient
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public AuctionServiceHttpClient(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<List<Item>> GetItemsAsync()
        {
            var db = await DB.InitAsync("Search");
            var lastUpdated = await db.Find<Item, string?>()
                .Sort(b => b.Descending(i => i.CreatedAt))
                .Project(i => i.UpdatedAt.ToString())
                .ExecuteFirstAsync();

            return await _httpClient.GetFromJsonAsync<List<Item>>(_config["AuctionServiceUrl"]+ $"api/auctions?startDate={lastUpdated}");
        }
    }
}
