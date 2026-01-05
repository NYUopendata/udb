using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries.ErrorExport
{
    public class CanNotImportManager : AbstractErrorItem<CanNotImportManagerViewModel>
    {
        public override string[] Headers => new string[] { "學年度", "學校統計處代碼", "校庫學校唯一識別碼", "學校名稱", "校庫學院唯一識別碼", "學院名稱", "校庫單位唯一識別碼", "學系名稱", "教師名稱", "職稱", "電話區碼", "電話號碼", "分機號碼", "傳真區碼", "傳真號碼", "公務電子郵件信箱", "錯誤原因","來源資料表" };

    }

    public class CanNotImportManagerViewModel:ValueObject
    {
        public string Year { get; set; }
        public string SourceId { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string CollegeId { get; set; }

        public string CollegeName { get; set; }

        public string DepartmentId { get; set; }

        public string DepartmentName { get; set; }

        public string TeacherName { get; set; }

        public string JobTitle { get; set; }

        public string AreaPhoneNumber { get; set; }

        public string PhoneNumber { get; set; }

        public string Extension { get; set; }

        public string AreaFax { get; set; }

        public string Fax { get; set; }

        public string Email { get; set; }

        public string Comment { get; set; }

        public string SourceTable { get; set; }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Year;
            yield return UniversityId;
            yield return SourceId ;
            yield return UniversityName ;
            yield return CollegeId ;
            yield return CollegeName ;
            yield return DepartmentId ;
            yield return DepartmentName ;
            yield return TeacherName ;
            yield return JobTitle ;
            yield return AreaPhoneNumber ;
            yield return PhoneNumber ;
            yield return Extension ;
            yield return AreaFax ;
            yield return Fax ;
            yield return Email ;
            yield return Comment ;
            yield return SourceTable;
        }
    }
}
