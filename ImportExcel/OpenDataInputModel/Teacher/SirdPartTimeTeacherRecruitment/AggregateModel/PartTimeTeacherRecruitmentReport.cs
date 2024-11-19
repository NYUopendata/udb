using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherRecruitment.Entity;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherRecruitment.AggregateModel
{
    public class PartTimeTeacherRecruitmentReport : AbstractReport<PartTimeTeacherRecruitment>
    {
        public PartTimeTeacherRecruitmentReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }
    }
}
