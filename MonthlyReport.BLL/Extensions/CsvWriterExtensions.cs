using CsvHelper;
using MonthlyReport.BLL.Models;
using System.Dynamic;

namespace MonthlyReport.BLL.Extensions
{
    public static class CsvWriterExtensions
    {
        public static ValueTask AddRows(this CsvWriter csv, ExportModel exportModel)
        {
            if (exportModel.Columns.Length == 0 || exportModel.Data.Count == 0)
                return ValueTask.CompletedTask;

            var records = new List<object>();

            foreach (var record in exportModel.Data)
            {
                var recordDictionary = new ExpandoObject() as IDictionary<string, object?>;

                if (record == null)
                    continue;

                foreach (var column in exportModel.Columns)
                {
                    var property = record.AsObject().AsEnumerable().Single(p => p.Key == column.Property);

                    recordDictionary[property.Key] = property.GetValue();
                }

                records.Add(recordDictionary);
            }

            return csv.WriteRecordsAsync(records);
        }

        public static ValueTask AddHeader(this CsvWriter csv, ExportModel exportModel)
        {
            if (exportModel.Columns.Length == 0)
                return ValueTask.CompletedTask;

            var columnNames = exportModel.Columns
                .Select(c => c.Name)
                .ToArray();

            foreach (var columnName in columnNames)
            {
                csv.WriteField(columnName);
            }

            return csv.EndRecordAsync();
        }
    }
}
