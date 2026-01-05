using ImportExcel.OpenData.School;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class MemberOfTheBoardRelativeByBloodProcessor : ReportProcessorBase
    {
        public override string ReportType => "MemberOfTheBoardRelativeByBlood";
        public override string FormName => "Member Of The Board Relative By Blood";

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmMemberOfTheBoardRelativeByBlood();
            form.ProcessSummary();
        }
    }
}
