using ImportExcel.OpenDataInputModel.School.StatTeacherCourseRatios.Entity;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.SirdStudentInternshipSituation.Entity;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.School.StatTeacherCourseRatios.AggregateModel
{
    public class TeacherTeachingRatioReport : AbstractReport<TeacherTeachingRatio>
    {
        public TeacherTeachingRatioReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }
    }
}