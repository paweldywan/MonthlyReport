using MonthlyReport.BLL.Models;
using MonthlyReport.DAL.Entities;

namespace MonthlyReport.BLL.Mappers
{
    public static class EntryMapper
    {
        public static Entry Map(EntryCreateRequest request, string userId)
        {
            var entry = new Entry
            {
                Task = request.Task,
                DateFrom = request.DateFrom,
                DateTo = request.DateTo,
                UserId = userId
            };

            entry.SetDatesAndHours();
            return entry;
        }
    }
}
