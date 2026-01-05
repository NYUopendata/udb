using ImportExcel.StatService;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;
using ImportExcel.OpenData;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatUniversityAreaOfLandProcessor : ReportProcessorBase
    {
        public override string ReportType => "STAT_UNIVERSITY_AREA_OF_LAND";
        public override string FormName => "STAT_UNIVERSITY_AREA_OF_LAND";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmStatUniversityAreaOfLand { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
