using Microsoft.AspNetCore.Identity;
using SalonFryzjerski.Models;

namespace SalonFryzjerski.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        // Tworzenie ról
        string[] roles = { "Admin", "User" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Konto administratora
        const string adminEmail = "admin@salon.pl";
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "Anna",
                LastName = "Kowalska",
                EmailConfirmed = true
            };
            
            var result = await userManager.CreateAsync(admin, "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }

        // Przykładowe konto użytkownika
        const string userEmail = "klient@salon.pl";
        if (await userManager.FindByEmailAsync(userEmail) is null)
        {
            var client = new AppUser
            {
                UserName = userEmail,
                Email = userEmail,
                FirstName = "Jan",
                LastName = "Nowak",
                EmailConfirmed = true
            };
            
            var result = await userManager.CreateAsync(client, "Klient123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(client, "User");
            }
        }

        // Przykładowe usługi fryzjerskie
        if (!context.Services.Any())
        {
            context.Services.AddRange(
                new Service
                {
                    Name = "Strzyżenie damskie",
                    Description = "Mycie, strzyżenie dopasowane do kształtu twarzy oraz modelowanie.",
                    Price = 120m,
                    DurationMinutes = 60
                },
                new Service
                {
                    Name = "Strzyżenie męskie",
                    Description = "Klasyczne lub nowoczesne strzyżenie maszynką i nożyczkami z myciem.",
                    Price = 70m,
                    DurationMinutes = 30
                },
                new Service
                {
                    Name = "Koloryzacja całościowa",
                    Description = "Jednolita koloryzacja z odżywką regenerującą i suszeniem.",
                    Price = 260m,
                    DurationMinutes = 120
                },
                new Service
                {
                    Name = "Modelowanie i pielęgnacja",
                    Description = "Mycie, maska odbudowująca oraz układanie włosów na szczotkę lub fale.",
                    Price = 95m,
                    DurationMinutes = 45
                },
                new Service
                {
                    Name = "Strzyżenie brody i wąsów",
                    Description = "Trymowanie, nadanie konturu oraz pielęgnacja olejkiem.",
                    Price = 55m,
                    DurationMinutes = 25
                }
            );

            await context.SaveChangesAsync();
        }

        // Przykładowe wolne terminy na najbliższe 5 dni
        if (!context.TimeSlots.Any())
        {
            var slots = new List<TimeSlot>();
            var startDate = DateTime.Today.AddDays(1);
            int[] hours = { 10, 12, 14, 16 };

            for (int day = 0; day < 5; day++)
            {
                var currentDay = startDate.AddDays(day);
                foreach (var hour in hours)
                {
                    slots.Add(new TimeSlot
                    {
                        StartTime = currentDay.AddHours(hour),
                        IsAvailable = true
                    });
                }
            }

            context.TimeSlots.AddRange(slots);
            await context.SaveChangesAsync();
        }
    }
}