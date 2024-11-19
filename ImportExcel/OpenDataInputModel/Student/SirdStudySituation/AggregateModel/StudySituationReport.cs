using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.SirdStudySituation.Entity;
using ImportExcel.Report;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudySituation.AggregateModel
{
    public class StudySituationReport : AbstractReport<StudySituation>
    {
        internal StudySituationReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }

        public static StudySituationReport CreateNew(string dataSource, string trxDate)
            => new StudySituationReport(dataSource, trxDate);
    }
}
