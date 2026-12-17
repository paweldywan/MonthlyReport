using MonthlyReport.BLL.Constants;
using MonthlyReport.BLL.Enums;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;

namespace MonthlyReport.BLL.Services.Exporters
{
    public class XlsExporter : ExcelExporter
    {
        public override ExportType Format => ExportType.Xls;

        protected override IWorkbook CreateWorkbook() => new HSSFWorkbook();

        protected override string MimeType => ExportConstants.XlsMimeType;
    }
}