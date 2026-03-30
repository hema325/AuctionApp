using MongoDB.Driver;
using MongoDB.Entities;
using SearchService.HttpClients;
using SearchService.Models;
using System.Text.Json;

namespace SearchService.Data
{
    public class DbContextInitializer
    {
        private readonly IConfiguration _config;
        private readonly AuctionServiceHttpClient _auctionClient;

        public DbContextInitializer(IConfiguration config, AuctionServiceHttpClient auctionClient)
        {
            _config = config;
            _auctionClient = auctionClient;
        }

        public async Task InitailizeAsync()
        {
            var db = await DB.InitAsync("Search", MongoClientSettings.FromConnectionString(_config.GetConnectionString("Mongo")));
            await db.Index<Item>()
                .Key(i => i.Make, KeyType.Text)
                .Key(i => i.Model, KeyType.Text)
                .Key(i => i.Color, KeyType.Text)
                .CreateAsync();

            if(await db.CountAsync<Item>() == 0)
            {
                //var json = File.ReadAllText("Data/Items.json");
                //var items = JsonSerializer.Deserialize<List<Item>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                var items = await _auctionClient.GetItemsAsync();

                await db.SaveAsync(items);
            }
        }
    }
}
