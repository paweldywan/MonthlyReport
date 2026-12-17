using MonthlyReport.BLL.Constants;
using MonthlyReport.BLL.Enums;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace MonthlyReport.BLL.Services.Exporters
{
    public class XlsxExporter : ExcelExporter
    {
        public override ExportType Format => ExportType.Xlsx;

        protected override IWorkbook CreateWorkbook() => new XSSFWorkbook();

        protected override string MimeType => ExportConstants.XlsxMimeType;
    }
}