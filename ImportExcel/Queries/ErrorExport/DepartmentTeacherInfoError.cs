using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries.ErrorExport
{
    public class DepartmentTeacherInfoError : AbstractErrorItem<DepartmentTeacherInfoErrorViewModel>
    {
        public override string[] Headers => new string[] { "校庫學校唯一識別碼", "學校統計處代碼", "學校名稱", "校庫學系唯一識別碼","學系代碼", "學系名稱", "教師姓名", "聘書職級", "學術專長", "最高畢業學歷學位", "錯誤原因","來源資料表"};
    }

    public class DepartmentTeacherInfoErrorViewModel : ValueObject
    {
        public string SourceId { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string DepartmentSourceId { get; set; }
        public string DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string TeacherName { get; set; }
        public string Rank { get; set; }
        public string Expertise { get; set; }
        public string Education { get; set; }
        public string Reason { get; set; }
        public string SourceTable { get; set; }

        public override IEnumerable<object> GetAtomicValues()
        {
             yield return SourceId ;
             yield return UniversityId ;
             yield return UniversityName ;
             yield return DepartmentSourceId ;
             yield return DepartmentId ;
             yield return DepartmentName ;
             yield return TeacherName ;
             yield return Rank ;
             yield return Expertise ;
             yield return Education ;
             yield return Reason ;
            yield return SourceTable;
    }
    }
}
