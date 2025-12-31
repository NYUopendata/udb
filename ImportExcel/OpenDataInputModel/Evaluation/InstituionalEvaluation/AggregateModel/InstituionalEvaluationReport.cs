using ImportExcel.OpenDataInputModel.Evaluation.InstituionalEvaluation.Entity;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Evaluation.InstituionalEvaluation.AggregateModel
{
    public class InstituionalEvaluationReport : AbstractReport<InstituionalEvaluationRows>
    {
        public InstituionalEvaluationReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }

        public void CreateNewRow(int index, InstituionalEvaluation entity)
        {
            AddDataRow(new InstituionalEvaluationRows(index, entity));
        }
    }
}
