using ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.Entity;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.AggregateModel
{
    public sealed class SirdSpinOutAndCooperativeReport : AbstractReport<SirdSpinOutAndCooperativeInfo>
    {
        internal SirdSpinOutAndCooperativeReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {

        }
        public static SirdSpinOutAndCooperativeReport CreateNew(string dataSource, string trxDate)
            =>new SirdSpinOutAndCooperativeReport(dataSource,trxDate);

    }
}
