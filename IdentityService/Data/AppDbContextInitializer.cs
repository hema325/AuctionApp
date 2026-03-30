using IdentityService.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Data
{
    public class AppDbContextInitializer
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AppDbContextInitializer(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task InitializeAsync()
        {
            if((await _context.Database.GetPendingMigrationsAsync()).Count() > 0)
            {
                await _context.Database.MigrateAsync();
            }

            if(!await _userManager.Users.AnyAsync())
            {
                var user = new ApplicationUser
                {
                    UserName = "hema",
                    Email = "hema@gmail.com",
                };

                await _userManager.CreateAsync(user, "Hema123!");
            }
        }
    }
}
