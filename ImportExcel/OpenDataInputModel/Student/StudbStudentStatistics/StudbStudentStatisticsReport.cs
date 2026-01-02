using ImportExcel.Report;

namespace ImportExcel.OpenDataInputModel.Student.StudbStudentStatistics
{
    public class StudbStudentStatisticsReport : AbstractReport<StudbStudentStatisticsRow>
    {
        public StudbStudentStatisticsReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }
    }
}
