using ImportExcel.OpenData.School;
using ImportExcel.OpenData.Teacher;
using ImportExcel.Queries;
using ImportExcel.ReportProcessing;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class MoeLectureInfoProcessor : ReportProcessorBase
    {
        private readonly IUniversityQueryService _university;

        public override string ReportType => "MoeLectureInfo";
        public override string FormName => "Moe Lecture Info";

        public MoeLectureInfoProcessor(IUniversityQueryService university)
        {
            _university = university ?? throw new System.ArgumentNullException(nameof(university));
        }

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            var form = new FrmMoeLectureInfo(_university);
            form.ProcessSummary();
        }
    }
}
