using MonthlyReport.BLL.Enums;
using MonthlyReport.BLL.Models;

namespace MonthlyReport.BLL.Interfaces
{
    public interface IExporter
    {
        ExportType Format { get; }
        Task<(Stream stream, string fileName, string mimeType)> ExportAsync(ExportModel exportModel);
    }
}
