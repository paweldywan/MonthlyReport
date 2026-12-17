using MonthlyReport.BLL.Models;
using MonthlyReport.BLL.Models.Filter;
using MonthlyReport.DAL.Entities;

namespace MonthlyReport.BLL.Interfaces
{
    public interface IEntryService
    {
        Task Add(EntryCreateRequest request, string userId);
        Task<bool> Delete(int id, string userId);
        Task<List<Entry>> Get(EntryFilter filter, string userId);
        Task<bool> Update(EntryUpdateRequest request, string userId);
    }
}
