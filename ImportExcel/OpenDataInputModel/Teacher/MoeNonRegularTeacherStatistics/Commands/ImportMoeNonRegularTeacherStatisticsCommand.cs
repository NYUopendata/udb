using ImportExcel.OpenDataInputModel.Teacher.MoeNonRegularTeacherStatistics.Dto;
using System.Collections.Generic;

namespace ImportExcel.OpenDataInputModel.Teacher.MoeNonRegularTeacherStatistics.Commands
{
    /// <summary>
    /// Immutable command carrying MOE non-regular teacher statistics import data and metadata.
    /// </summary>
    public class ImportMoeNonRegularTeacherStatisticsCommand
    {
        public ImportMoeNonRegularTeacherStatisticsCommand(
            IEnumerable<MoeNonRegularTeacherStatisticsDto> rows,
            string dataSource,
            string trxDate)
        {
            Rows = rows;
            DataSource = dataSource;
            TrxDate = trxDate;
        }

        /// <summary>
        /// Collection of DTOs parsed from Excel
        /// </summary>
        public IEnumerable<MoeNonRegularTeacherStatisticsDto> Rows { get; }

        /// <summary>
        /// Data source identifier (HEDB/TVEDB/STAT/ACCOUNTING/MOE)
        /// </summary>
        public string DataSource { get; }

        /// <summary>
        /// Transaction date (system datetime)
        /// </summary>
        public string TrxDate { get; }
    }
}
