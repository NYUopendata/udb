using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatUniversityLibearyProcessor : ReportProcessorBase
    {
        public override string ReportType => "STAT_UNIVERSITY_LIBEARY";
        public override string FormName => "STAT_UNIVERSITY_LIBEARY";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatUniversityLibeary { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
