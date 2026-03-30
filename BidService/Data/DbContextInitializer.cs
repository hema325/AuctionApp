using MongoDB.Driver;
using MongoDB.Entities;

namespace BidService.Data
{
    public class DbContextInitializer
    {
        private readonly IConfiguration _config;

        public DbContextInitializer(IConfiguration config)
        {
            _config = config;
        }

        public async Task InitializeAsync()
        {
            var db = await DB.InitAsync("Bids", MongoClientSettings.FromConnectionString(_config["ConnectionStrings:Mongo"]));
        }
    }
}
