using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.ReportBase.Interface
{
    public interface IReportDisplayForm : IRepository<SBR_REPORT_DISPLAY_FORM>
    {
        string[] GetExportSheetColumn(string reportId,bool IsAuthenticated, ExportColumnType sheetColumn, string @formName = null);

        bool ColumnSettingHasNextVersion(string reportId);
    }      
}
