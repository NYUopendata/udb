using ImportExcel.OpenDataInputModel.Evaluation.Evaluation.Dto;
using System.Collections.Generic;

namespace ImportExcel.OpenDataInputModel.Evaluation.Evaluation.Commands
{
    public class ImportInstituionalEvaluationsCommand
    {
        public ImportInstituionalEvaluationsCommand(
            IEnumerable<InstituionalEvaluationDto> rows,
            string dataSource,
            string trxDate)
        {
            Rows = rows;
            DataSource = dataSource;
            TrxDate = trxDate;
        }

        public IEnumerable<InstituionalEvaluationDto> Rows { get; }
        public string DataSource { get; }
        public string TrxDate { get; }
    }
}
