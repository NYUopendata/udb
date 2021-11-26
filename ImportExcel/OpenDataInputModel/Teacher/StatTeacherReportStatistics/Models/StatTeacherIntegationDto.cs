using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics.Models
{
    public class StatTeacherIntegationDto
    {
        public int RowIndex { get; private set; }
        public string Year { get; private set; }
        public string UniversityId { get; private set; }
        public string UniversityName { get; private set; }
        public string DepartmentId { get; private set; }
        public string DepartmentName { get; private set; }
        public string Regular { get; private set; }
        public string Nation { get; private set; }
        public string NationName { get; private set; }
        public string Organization { get; private set; }
        public string Age { get; private set; }
        public string Education { get; private set; }
        public string TeacherKind { get; private set; }
        public string ContrackRank { get; private set; }
        public string Gender { get; private set; }
        public string Count { get; private set; }
        public StatTeacherIntegationDto(int rowIndex)
        {
            RowIndex = rowIndex;
        }

        public void UpdateYear(string year) => Year = year;
        public void UpdateUniversityId(string id) => UniversityId = id;
        public void UpdateUniversityName(string name) => UniversityName = name;
        public void UpdateDepartmentId(string id) => DepartmentId = id;
        public void UpdateDepartmentName(string name) => DepartmentName = name;
        public void UpdateRegRegular(string name) => Regular = name;
        public void UpdateOrganization(string name) => Organization = name;
        public void UpdateNationId(string id) => Nation = id;
        public void UpdateNationName(string name) => NationName = name;
        public void UpdateAge(string name) => Age = name;
        public void UpdateEducation(string name) => Education = name;
        public void UpdateTeacherKind(string name) => TeacherKind = name;
        public void UpdateContrackRank(string name) => ContrackRank = name;
        public void UpdateGender(string name) => Gender = name;
        public void UpdateCount(string count) => Count = count;
    }
}
