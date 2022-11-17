using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared.Report
{
    public interface IReport
    {
        string Period { get;}
        string DataSource { get;}
        string ImportType { get;}
        string ReportState { get;}
        string ApprovedBy { get;}
        string TrxDate { get;}
    }
}
