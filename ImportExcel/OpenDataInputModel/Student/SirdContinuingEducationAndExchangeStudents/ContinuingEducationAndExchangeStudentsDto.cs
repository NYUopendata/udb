using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents
{
    public class ContinuingEducationAndExchangeStudentsDto
    {
        public int RowIndex { get; private set; }
        public string Year { get; private set; }
        public string Semester { get; private set; }

        public string UniversityId { get; private set; }

        public string College { get; private set; }

        public string DepartmentId { get; private set; }

        public string DepartmentName { get; private set; }

        public string EducationSystemId { get; private set; }

        public string EducationSystemName { get; private set; }

        public string NationId { get; private set; }

        public string NationName { get; private set; }

        public string OrganizeChineseName { get; private set; }

        public string OrganizeEnglishName { get; private set; }

        public string Category { get; private set; }

        public string LearnChinese { get; private set; }

        public string Male { get; private set; }

        public string Female { get; private set; }

        public ContinuingEducationAndExchangeStudentsDto(int rowIndex)
        {
            RowIndex = rowIndex;
        }

        public ContinuingEducationAndExchangeStudentsDto(int rowindex, string year, string semester,
            string universityId, string college, string departmentId, string departmentName,
            string educationSystemId, string educationSystemName,
            string nationId, string nationName,
            string orgainzeChineseName,string organizeEnglishName,
            string category,string learnChinese,
            string male,string female)
        {
            RowIndex = rowindex;
            Year = year;
            Semester = semester;
            UniversityId = universityId;
            College = college;
            DepartmentId = departmentId;
            DepartmentName = departmentName;
            EducationSystemId = educationSystemId;
            EducationSystemName = educationSystemName;
            NationId = nationId;
            NationName = nationName;
            OrganizeChineseName = orgainzeChineseName;
            OrganizeEnglishName = organizeEnglishName;
            Category = category;
            LearnChinese = learnChinese;
            Male = male;
            Female = female;
        }

        public void UpdateYear(string year) => Year = year;
        public void UpdateSemester(string semester) => Semester = semester;
        public void UpdateUniversityId(string id) => UniversityId = id;
        public void UpdateCollege(string name) => College = name;
        public void UpdateDepartmentId(string id) => DepartmentId = id;
        public void UpdateDepartmentName(string name) => DepartmentName = name;
        public void UpdateEduSystemId(string id) => EducationSystemId = id;
        public void UpdateEduSystemName(string name) => EducationSystemName = name;
        public void UpdateNationId(string id) => NationId = id;
        public void UpdateNationName(string name) => NationName = name;
        public void UpdateOrganizeChineseName(string name) => OrganizeChineseName = name;
        public void UpdateOrganizeEnglishName(string name) => OrganizeEnglishName = name;
        public void UpdateCategory(string category) => Category = category;
        public void UpdateLearnChinese(string learnChinese) => LearnChinese = learnChinese;
        public void UpdateMale(string male) => Male = male;
        public void UpdateFemale(string female) => Female = female;

    }
}
