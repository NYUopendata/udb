using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdJointDualDegreeStudentsStatistics.Command
{
    public class CreateJointDualDegreeStudentCommand
    {
        public string Year { get; set; }
        public string Semester { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string College { get; set; }
        public string DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string EduSystemId { get; set; }
        public string EduSystemName { get; set; }
        public string NationId { get; set; }
        public string NationName { get; set; }
        public string CooperationChtName { get; set; }
        public string CopperationEngName { get; set; }
        public string DegreeId { get; set; }
        public string DegreeName { get; set; }
        public string MaleOfNativeStudent{ get; set; }
        public string FemaleOfNativeStudent { get; set; }
        public string MaleOfOppositeStudent { get; set; }
        public string FemaleOfOppositeStudent { get; set; }
        public string MaleOfNativeStudentEarend { get; set; }
        public string FemaleOfNatioveStudentEarend { get; set; }
        public string MaleOfOppositeStudentEarend { get; set; }
        public string FemaleOfOppositeStudentEarend { get; set; }
    }
}
