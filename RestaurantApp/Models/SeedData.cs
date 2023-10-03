using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RestaurantApp.Data;

namespace RestaurantApp.Models
{
    public class SeedData
    {
        public static async void Initialize(IServiceProvider serviceProvider)
        {
            using (
                var context = new ApplicationDbContext(
                    serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()
                )
            )
            {
                ApplicationUser[] users = {
                new ApplicationUser
                {
                    Email = "manager_a@example.com",
                    EmailConfirmed = true,
                    LockoutEnabled = true,
                    SecurityStamp = Guid.NewGuid().ToString().ToUpper(),
                    RestaurantId = 1
                },
                new ApplicationUser
                {
                    Email = "manager_b@example.com",
                    EmailConfirmed = true,
                    LockoutEnabled = true,
                    SecurityStamp = Guid.NewGuid().ToString().ToUpper(),
                    RestaurantId = 2
                },
                new ApplicationUser
                {
                    Email = "manager_c@example.com",
                    EmailConfirmed = true,
                    LockoutEnabled = true,
                    SecurityStamp = Guid.NewGuid().ToString().ToUpper(),
                    RestaurantId = 3
                }
            };

                var roleStore = new RoleStore<IdentityRole>(context);

                if (!context.Roles.Any(r => r.Name == "Staff"))
                {
                    await roleStore.CreateAsync(new IdentityRole { Name = "Staff", NormalizedName = "Staff" });
                }
                
                foreach (ApplicationUser user in users)
                {
                    if (!context.Users.Any(u => u.Email == user.Email))
                    {
                        user.UserName = user.Email;
                        user.NormalizedUserName = user.UserName.ToUpper();
                        user.NormalizedEmail = user.Email.ToUpper();

                        var password = new PasswordHasher<ApplicationUser>();
                        var hashed = password.HashPassword(user, "password");
                        user.PasswordHash = hashed;
                        var userStore = new UserStore<ApplicationUser>(context);
                        await userStore.CreateAsync(user);
                        await userStore.AddToRoleAsync(user, "Staff");
                    }
                }

                await context.SaveChangesAsync();
            }
        }
    }
}

