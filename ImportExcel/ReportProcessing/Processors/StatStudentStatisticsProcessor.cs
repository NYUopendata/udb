using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using ImportExcel.ReportProcessing;
using IP_Web.Domain.System;
using System.Collections.Generic;

namespace ImportExcel.ReportProcessing.Processors
{
    public class StatStudentStatisticsProcessor : ReportProcessorBase
    {
        private readonly InputDataAction<STAT_STUDENT_STATISTICS> _statStudentStatistics;

        public override string ReportType => "STAT_STUDENT_STATISTICS";
        public override string FormName => "STAT Student Statistics";

        public StatStudentStatisticsProcessor(InputDataAction<STAT_STUDENT_STATISTICS> statStudentStatistics)
        {
            _statStudentStatistics = statStudentStatistics ?? throw new System.ArgumentNullException(nameof(statStudentStatistics));
        }

        protected override void ProcessInternal(Dictionary<string, string> dynamicArgList)
        {
            _statStudentStatistics.ProcessSummary();
        }
    }
}
