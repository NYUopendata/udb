using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatUniversityLibearyAvgFeeProcessor : ReportProcessorBase
    {
        public override string ReportType => "STAT_UNIVERSITY_LIBEARY_AVG_FEE";
        public override string FormName => "STAT_UNIVERSITY_LIBEARY_AVG_FEE";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatUniversityLibearyAvgFee { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
