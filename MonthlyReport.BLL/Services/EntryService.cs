using Microsoft.EntityFrameworkCore;
using MonthlyReport.BLL.Enums;
using MonthlyReport.BLL.Interfaces;
using MonthlyReport.BLL.Models;
using MonthlyReport.BLL.Models.Filter;
using MonthlyReport.BLL.Mappers;
using MonthlyReport.DAL;
using MonthlyReport.DAL.Entities;
using System.Diagnostics.CodeAnalysis;

namespace MonthlyReport.BLL.Services
{
    public class EntryService(MonthlyReportContext context) : IEntryService
    {
        [SuppressMessage("Performance", "CA1862:Use the 'StringComparison' method overloads to perform case-insensitive string comparisons", Justification = "EF Core cannot use it")]
        public Task<List<Entry>> Get(EntryFilter filter, string userId)
        {
            var query = context.Entries
                .Where(e =>
                    (filter.Task == null || e.Task.ToLower().Contains(filter.Task.ToLower())) &&
                    (!filter.DateFrom.HasValue || e.DateFrom >= filter.DateFrom) &&
                    (!filter.DateTo.HasValue || e.DateTo <= filter.DateTo) &&
                    (!filter.HoursFrom.HasValue || e.Hours >= filter.HoursFrom) &&
                    (!filter.HoursTo.HasValue || e.Hours <= filter.HoursTo) &&
                    e.UserId == userId
                );

            if (filter.Sort?.Property is not { Length: > 0 } property || filter.Sort.Direction is not { } direction)
            {
                query = query.OrderByDescending(e => e.DateTo);
            }
            else
            {
                query = (property.ToLowerInvariant(), direction) switch
                {
                    ("task", SortDirection.Asc) => query.OrderBy(e => e.Task),
                    ("task", SortDirection.Desc) => query.OrderByDescending(e => e.Task),
                    ("datefrom", SortDirection.Asc) => query.OrderBy(e => e.DateFrom),
                    ("datefrom", SortDirection.Desc) => query.OrderByDescending(e => e.DateFrom),
                    ("dateto", SortDirection.Asc) => query.OrderBy(e => e.DateTo),
                    ("dateto", SortDirection.Desc) => query.OrderByDescending(e => e.DateTo),
                    ("hours", SortDirection.Asc) => query.OrderBy(e => e.Hours),
                    ("hours", SortDirection.Desc) => query.OrderByDescending(e => e.Hours),
                    ("id", SortDirection.Asc) => query.OrderBy(e => e.Id),
                    ("id", SortDirection.Desc) => query.OrderByDescending(e => e.Id),
                    _ => query.OrderByDescending(e => e.DateTo)
                };
            }

            return query.ToListAsync();
        }

        public async Task Add(EntryCreateRequest request, string userId)
        {
            context.Entries.Add(EntryMapper.Map(request, userId));
            await context.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id, string userId)
        {
            return await context.Entries
                .Where(e => e.Id == id && e.UserId == userId)
                .ExecuteDeleteAsync() > 0;
        }

        public async Task<bool> Update(EntryUpdateRequest request, string userId)
        {
            var entry = await context.Entries
                .SingleOrDefaultAsync(e => e.Id == request.Id && e.UserId == userId);

            if (entry is null)
            {
                return false;
            }

            entry.Task = request.Task;
            entry.DateFrom = request.DateFrom;
            entry.DateTo = request.DateTo;
            entry.SetDatesAndHours();

            await context.SaveChangesAsync();
            return true;
        }
    }
}
