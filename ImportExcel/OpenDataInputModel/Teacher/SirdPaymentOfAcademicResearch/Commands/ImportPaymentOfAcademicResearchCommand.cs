using ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.Dto;
using System.Collections.Generic;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.Commands
{
    public class ImportPaymentOfAcademicResearchCommand
    {
        public ImportPaymentOfAcademicResearchCommand(
            IEnumerable<PaymentOfAcademicResearchDto> rows,
            string dataSource,
            string trxDate)
        {
            Rows = rows;
            DataSource = dataSource;
            TrxDate = trxDate;
        }

        public IEnumerable<PaymentOfAcademicResearchDto> Rows { get; }
        public string DataSource { get; }
        public string TrxDate { get; }
    }
}
