using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Service.Interface
{
    public interface IReportService<TViewModel, TEntity, TRepository> : IService<TViewModel, TEntity, TRepository>
    {
        //20181101 匯出檔案(統計說明,表頭、colum)改寫至各service取值
        string[] ExportStatisticalDefinition(bool IsAuthenticated);

        string[] ExportSheetHeader(bool IsAuthenticated);

        string[] ExportSheetColumn(bool IsAuthenticated);
    }
}