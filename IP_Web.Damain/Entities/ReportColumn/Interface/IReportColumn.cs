using IP_Web.Domain.Entities.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Entities.ReportColumn.Interface
{
    public interface IReportColumn
    {
        string ColumnId { get; set; }
        string ColumnName { get; set; }
        bool IsDisplay { get; set; }
        bool IsExport { get; set; }
        ColumnNodeType NodeType { get; set; }
    }
}