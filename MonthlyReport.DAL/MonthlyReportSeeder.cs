using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MonthlyReport.DAL.Entities;

namespace MonthlyReport.DAL
{
    public class MonthlyReportSeeder(MonthlyReportContext context, UserManager<IdentityUser> userManager)
    {
        public async Task MigrateAsync()
        {
            if ((await context.Database.GetPendingMigrationsAsync()).Any())
            {
                await context.Database.MigrateAsync();
            }
        }

        public async Task SeedSampleDataAsync(string email, string password)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user is null)
            {
                user = new IdentityUser(email) { Email = email };
                var result = await userManager.CreateAsync(user, password);

                if (!result.Succeeded)
                {
                    var errors = string.Join("; ", result.Errors.Select(error => error.Description));
                    throw new InvalidOperationException($"Could not create the sample user: {errors}");
                }
            }

            if (await context.Entries.AnyAsync(entry => entry.UserId == user.Id))
            {
                return;
            }

            var entries = Enumerable.Range(1, 10)
                .Select(day =>
                {
                    var date = new DateTimeOffset(2024, 9, day, 8, 0, 0, TimeSpan.Zero);
                    var entry = new Entry
                    {
                        Task = $"Task {day}",
                        DateFrom = date,
                        DateTo = date.AddHours(8),
                        UserId = user.Id
                    };
                    entry.SetDatesAndHours();
                    return entry;
                });

            context.Entries.AddRange(entries);
            await context.SaveChangesAsync();
        }
    }
}
