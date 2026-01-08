using ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.Dto;
using System.Collections.Generic;

namespace ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.Commands
{
    public class ImportMoeNonRegularTeacherAvgSalaryCommand
    {
        public ImportMoeNonRegularTeacherAvgSalaryCommand(
            IEnumerable<MoeNonRegularTeacherAvgSalaryDto> rows,
            string dataSource,
            string trxDate)
        {
            Rows = rows;
            DataSource = dataSource;
            TrxDate = trxDate;
        }

        public IEnumerable<MoeNonRegularTeacherAvgSalaryDto> Rows { get; }
        public string DataSource { get; }
        public string TrxDate { get; }
    }
}
