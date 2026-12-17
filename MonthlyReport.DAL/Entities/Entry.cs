using Microsoft.AspNetCore.Identity;
using MonthlyReport.DAL.Extensions;

namespace MonthlyReport.DAL.Entities
{
    public class Entry
    {
        public int Id { get; set; }

        public required string Task { get; set; }

        public DateTimeOffset DateFrom { get; set; }

        public DateTimeOffset DateTo { get; set; }

        public double Hours { get; set; }

        public required string UserId { get; set; }

        public virtual IdentityUser? User { get; set; }

        public void SetDatesAndHours()
        {
            DateFrom = DateFrom.TruncateSeconds();
            DateTo = DateTo.TruncateSeconds();
            Hours = Math.Round((DateTo - DateFrom).TotalHours, 2);
        }
    }
}
