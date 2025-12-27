using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries.ErrorExport
{
    public class DepartmentManagerInfoError : AbstractErrorItem<DepartmentManagerInfoErrorViewModel>
    {
        public override string[] Headers => new string[] { "校庫學校唯一識別碼", "學校統計處代碼", "學校名稱", "校庫學系唯一識別碼", "單位代碼", "單位名稱", "校庫學術主管唯一識別碼", "教師姓名", "電話區碼", "電話號碼", "分機號碼", "傳真區碼", "傳真號碼", "公務電子郵件信箱", "錯誤原因" ,"來源資料表"};
    }

    public class DepartmentManagerInfoErrorViewModel : ValueObject
    {
        public string SourceId { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string DepartmentSourceId { get; set; }
        public string DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string TeacherSourceId { get; set; }
        public string TeacherName { get; set; }
        public string AreaPhone { get; set; }
        public string Phone { get; set; }
        public string Extension { get; set; }
        public string AreaFax { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string Reason { get; set; }
        public string SourceTable { get; set; }
        public override IEnumerable<object> GetAtomicValues()
        {
            yield return  SourceId ;
            yield return  UniversityId ;
            yield return  UniversityName ;
            yield return  DepartmentSourceId ;
            yield return  DepartmentId ;
            yield return  DepartmentName ;
            yield return  TeacherSourceId ;
            yield return  TeacherName ;
            yield return  AreaPhone ;
            yield return  Phone ;
            yield return  Extension ;
            yield return  AreaFax ;
            yield return  Fax ;
            yield return  Email ;
            yield return  Reason ;
            yield return SourceTable;
        }
    }
}

