using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries.ErrorExport
{
    public class EduSystemInfoError : AbstractErrorItem<EduSystemInfoErrorViewModel>
    {
        public override string[] Headers => new string[] { "校庫學校唯一識別碼", "學校代碼", "學校名稱", "校庫學院唯一識別碼", "學院名稱", "校庫學系唯一識別碼", "學系代碼", "學系名稱", "班別名稱", "學制名稱", "學位", "畢業學分", "一般修業年限", "最高修業年限", "學制狀態", "補充說明", "錯誤原因","來源資料表" };
    }

    public class EduSystemInfoErrorViewModel : ValueObject
    {
        public string UniversitySourceId { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string CollegeId { get; set; }
        public string CollegeName { get; set; }
        public string DepartmentSourceId { get; set; }
        public string DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string Class { get; set; }
        public string EdusystemName { get; set; }
        public string Level { get; set; }
        public string GraduateCredit { get; set; }
        public string RequireYear { get; set; }
        public string MaxRequireYear { get; set; }
        public string Status { get; set; }
        public string Comment { get; set; }
        public string Reason { get; set; }
        public string SourceTable { get; set; }
        public override IEnumerable<object> GetAtomicValues()
        {
            yield return UniversitySourceId;
            yield return UniversityId;
            yield return UniversityName;
            yield return CollegeId;
            yield return CollegeName;
            yield return DepartmentSourceId;
            yield return DepartmentId;
            yield return DepartmentName;
            yield return Class;
            yield return EdusystemName;
            yield return Level;
            yield return GraduateCredit;
            yield return RequireYear;
            yield return MaxRequireYear;
            yield return Status;
            yield return Comment;
            yield return Reason;
            yield return SourceTable;
    }
    }
}
