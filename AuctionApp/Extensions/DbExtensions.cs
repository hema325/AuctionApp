using AuctionService.Data;

namespace AuctionService.Extensions
{
    public static class DbExtensions
    {
        public static async Task InitializeDbAsync(this WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                var dbInitializer = scope.ServiceProvider.GetRequiredService<AppDbContextInitializer>();
                await dbInitializer.InitializeAsync();
            }
        }
    }
}
