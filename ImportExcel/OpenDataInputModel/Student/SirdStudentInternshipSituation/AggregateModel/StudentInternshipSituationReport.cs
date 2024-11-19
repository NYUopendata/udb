using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.SirdStudentInternshipSituation.Entity;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudentInternshipSituation.AggregateModel
{
    public class StudentInternshipSituationReport : AbstractReport<StudentInternshipSituation>
    {
        public StudentInternshipSituationReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }
    }
}
