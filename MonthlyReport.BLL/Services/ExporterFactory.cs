using MonthlyReport.BLL.Enums;
using MonthlyReport.BLL.Interfaces;

namespace MonthlyReport.BLL.Services
{
    public class ExporterFactory(IEnumerable<IExporter> exporters) : IExporterFactory
    {
        private readonly IReadOnlyDictionary<ExportType, IExporter> exportersByFormat =
            exporters.ToDictionary(exporter => exporter.Format);

        public IExporter CreateExporter(ExportType exportType) =>
            exportersByFormat.TryGetValue(exportType, out var exporter)
                ? exporter
                : throw new NotSupportedException($"Export type {exportType} is not supported.");
    }
}
