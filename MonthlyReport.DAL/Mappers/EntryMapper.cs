using MonthlyReport.DAL.Entities;
using MonthlyReport.DAL.Entities.New;

namespace MonthlyReport.DAL.Mappers
{
    public static class EntryMapper
    {
        public static Entry Map(NewEntry newEntry, string userId)
        {
            var entry = new Entry
            {
                Task = newEntry.Task,
                DateFrom = newEntry.DateFrom,
                DateTo = newEntry.DateTo,
                UserId = userId
            };

            entry.SetDatesAndHours();

            return entry;
        }
    }
}
