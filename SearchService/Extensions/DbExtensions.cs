using SearchService.Data;

namespace SearchService.Extensions
{
    public static class DbExtensions
    {
        public static async Task InitializeDbAsync(this WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                var initializer = scope.ServiceProvider.GetRequiredService<DbContextInitializer>();
                await initializer.InitailizeAsync();
            }
        }
    }
}
