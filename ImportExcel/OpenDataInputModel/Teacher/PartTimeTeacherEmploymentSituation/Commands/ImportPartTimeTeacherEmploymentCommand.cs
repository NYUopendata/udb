using ImportExcel.OpenDataInputModel.Teacher.PartTimeTeacherEmploymentSituation.Dto;
using System;
using System.Collections.Generic;

namespace ImportExcel.OpenDataInputModel.Teacher.PartTimeTeacherEmploymentSituation.Commands
{
    public class ImportPartTimeTeacherEmploymentCommand
    {
        public ImportPartTimeTeacherEmploymentCommand(
            IReadOnlyList<PartTimeTeacherEmploymentDto> rows,
            string dataSource,
            string trxDate)
        {
            if (rows == null)
                throw new ArgumentNullException(nameof(rows));
            if (rows.Count == 0)
                throw new ArgumentException("Rows cannot be empty.", nameof(rows));
            if (string.IsNullOrWhiteSpace(dataSource))
                throw new ArgumentException("DataSource is required.", nameof(dataSource));
            if (string.IsNullOrWhiteSpace(trxDate))
                throw new ArgumentException("TrxDate is required.", nameof(trxDate));

            Rows = rows;
            DataSource = dataSource;
            TrxDate = trxDate;
        }

        public IReadOnlyList<PartTimeTeacherEmploymentDto> Rows { get; }

        public string DataSource { get; }

        public string TrxDate { get; }
    }
}
