using ImportExcel.OpenData;
using ImportExcel.OpenData.Student;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class SirdAccommodationStatusProcessor : ReportProcessorBase
    {
        public override string ReportType => "SIRD_ACCOMMODATION_STATUS";
        public override string FormName => "SIRD Accommodation Status";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmSirdAccommodationStatus { DynamicArgList = dynamicArgList };
            form.ProcessSummary();
        }
    }
}
