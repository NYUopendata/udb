using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherNotRehireReason.Entity;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherNotRehireReason.AggregateModel
{
    public class PartTimeTeacherNotRehireReasonReport : AbstractReport<PartTimeTeacherNotRehireReason>
    {
        internal PartTimeTeacherNotRehireReasonReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }

        public static PartTimeTeacherNotRehireReasonReport CreateNew(string dataSource, string trxDate)
          => new PartTimeTeacherNotRehireReasonReport(dataSource, trxDate);
    }
}
