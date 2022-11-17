using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared.Report
{
    public abstract class AbstractReport: IReport
    {
        public string Period { get; private set; }
        public string DataSource { get; private set; }
        public string ImportType { get; private set; }
        public string ReportState { get; private set; }
        public string ApprovedBy { get; private set; }
        public string TrxDate { get; private set; }
    }
}
