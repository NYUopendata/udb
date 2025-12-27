using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries.ErrorExport
{
    public class CanNotImportTeacher : AbstractErrorItem<CanNotImportTeacherViewModel>
    {
        public override string[] Headers => new string[] { "校庫學校唯一識別碼", "學校代碼", "學校名稱", "校庫學院唯一識別碼", "學院名稱", "校庫學系唯一識別碼", "學系名稱", "校庫教師唯一識別碼", "教師名稱", "性別", "聘書職級", "借調", "最高學歷", "學術專長及研究", "錯誤原因" ,"來源資料表"};
    }

    public class CanNotImportTeacherViewModel : ValueObject
    {
        public string SourceId { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string CollegeId { get; set; }
        public string CollegeName { get; set; }
        public string DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string TeacherSourceId { get; set; }
        public string TeacherName { get; set; }
        public string Gender { get; set; }
        public string Rank { get; set; }
        public string Transfer { get; set; }
        public string EducationRank { get; set; }
        public string Expertise { get; set; }
        public string Reason { get; set; }
        public string SourceTable { get; set; }
        public override IEnumerable<object> GetAtomicValues()
        {
            yield return  SourceId;
            yield return  UniversityId;
            yield return  UniversityName;
            yield return  CollegeId;
            yield return  CollegeName;
            yield return  DepartmentId;
            yield return  DepartmentName;
            yield return  TeacherSourceId;
            yield return  TeacherName;
            yield return  Gender;
            yield return  Rank;
            yield return  Transfer;
            yield return  EducationRank;
            yield return  Expertise;
            yield return  Reason;
            yield return SourceTable;
        }
    }
}
