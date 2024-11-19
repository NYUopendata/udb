using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherTeachingHoursGreaterThanRules.Entity;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherTeachingHoursGreaterThanRules.AggregateModel
{
    public class RegularTeacherTeachingHoursGreaterThanRulesReport : AbstractReport<RegularTeacherTeachingHoursGreaterThanRules>
    {
        internal RegularTeacherTeachingHoursGreaterThanRulesReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }

        public static RegularTeacherTeachingHoursGreaterThanRulesReport CreateNew(string dataSource, string trxDate)
     => new RegularTeacherTeachingHoursGreaterThanRulesReport(dataSource, trxDate);
    }
}
