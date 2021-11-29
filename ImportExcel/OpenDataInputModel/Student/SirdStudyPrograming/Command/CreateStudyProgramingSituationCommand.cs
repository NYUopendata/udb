using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudyPrograming.Command
{
    public class CreateStudyProgramingSituationCommand
    {
        public string Year { get; set; }
        public string Semester { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string EduSystemId { get; set; }
        public string EduSystemName { get; set; }
        public string NormalStudent { get; set; }
        public string ProgramingStudent { get; set; }
        public string DigitalTechnologyStudent { get; set; }

        public CreateStudyProgramingSituationCommand()
        {

        }
    }
}
