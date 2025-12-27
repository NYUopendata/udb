using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.SirdStudentIntershipInstitution.Entity;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudentIntershipInstitution.AggregateModel
{
    public class StudentInternshipInstitutionReport : AbstractReport<StudentInternshipInstitution>
    {
        public StudentInternshipInstitutionReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }
    }
}
