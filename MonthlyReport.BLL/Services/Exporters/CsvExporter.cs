using CsvHelper;
using MonthlyReport.BLL.Constants;
using MonthlyReport.BLL.Enums;
using MonthlyReport.BLL.Extensions;
using MonthlyReport.BLL.Interfaces;
using MonthlyReport.BLL.Models;
using System.Globalization;

namespace MonthlyReport.BLL.Services.Exporters
{
    public class CsvExporter : IExporter
    {
        public ExportType Format => ExportType.Csv;

        public async Task<(Stream stream, string fileName, string mimeType)> ExportAsync(ExportModel exportModel)
        {
            var stream = new MemoryStream();

            using (var writer = new StreamWriter(stream, leaveOpen: true))
            {
                using var csv = CsvWriter.Create(writer, new CsvWriterOptions
                {
                    HasHeader = false,
                    FormatProvider = CultureInfo.InvariantCulture
                });

                await csv.AddHeader(exportModel);

                await csv.AddRows(exportModel);
            }

            stream.GoToStart();

            return (stream, exportModel.FileName, ExportConstants.CsvMimeType);
        }
    }
}
