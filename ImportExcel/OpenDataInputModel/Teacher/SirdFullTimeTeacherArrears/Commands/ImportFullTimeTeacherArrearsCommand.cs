using ImportExcel.OpenDataInputModel.Teacher.Dto;
using System.Collections.Generic;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdFullTimeTeacherArrears.Commands
{
    public class ImportFullTimeTeacherArrearsCommand
    {
        public ImportFullTimeTeacherArrearsCommand(
            IEnumerable<FullTimeTeacherArrearsDto> rows,
            string dataSource,
            string trxDate)
        {
            Rows = rows;
            DataSource = dataSource;
            TrxDate = trxDate;
        }

        public IEnumerable<FullTimeTeacherArrearsDto> Rows { get; }
        public string DataSource { get; }
        public string TrxDate { get; }
    }
}
