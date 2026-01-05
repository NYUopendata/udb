using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries.ErrorExport
{
    public class DepartmentInfoError : AbstractErrorItem<DepartmentInfoErrorViewModel>
    {
        public override string[] Headers => new string[] { "校庫學校唯一識別碼", "學校名稱", "校庫學院唯一識別碼", "學院名稱", "校庫學系唯一識別碼", "學系代碼", "學系名稱", "電子郵件", "電話區碼", "電話號碼", "分機號碼", "傳真區碼", "傳真號碼", "學系網址", "錯誤原因","來源資料表"};
    }

    public class DepartmentInfoErrorViewModel : ValueObject
    {
        public string SourceId { get; set; }
        public string UniversityName { get; set; }
        public string CollegeId { get; set; }
        public string CollegeName { get; set; }
        public string DepartmentSourceId { get; set; }
        public string DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string Email { get; set; }
        public string AreaPhoneNumber { get; set; }
        public string Phone { get; set; }
        public string Extension { get; set; }
        public string AreaFax { get; set; }
        public string Fax { get; set; }
        public string WebAddress { get; set; }
        public string Reason { get; set; }
        public string SourceTable { get; set; }
        public override IEnumerable<object> GetAtomicValues()
        {
            yield return  SourceId;
            yield return  UniversityName;
            yield return  CollegeId;
            yield return  CollegeName;
            yield return  DepartmentSourceId;
            yield return  DepartmentId;
            yield return  DepartmentName;
            yield return  Email;
            yield return  AreaPhoneNumber;
            yield return  Phone;
            yield return Extension;
            yield return  AreaFax;
            yield return  Fax;
            yield return  WebAddress;
            yield return  Reason;
            yield return SourceTable;
    }
    }
}
