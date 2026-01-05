using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries.ErrorExport
{
    public class UnitTeacherInfoError : AbstractErrorItem<UnitTeacherInfoErrorViewModel>
    {
        public override string[] Headers => new string[] { "校庫學校唯一識別碼", "學校代碼", "學校名稱", "校庫教師唯一識別碼", "教師姓名", "單位名稱", "聘書職級", "最高學歷", "學術專長及研究", "錯誤原因","來源資料表"};
    }

    public class UnitTeacherInfoErrorViewModel : ValueObject
    {
        public string SourceId { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string TeacherSourceId { get; set; }
        public string TeacherName { get; set; }
        public string Unit { get; set; }
        public string Rank { get; set; }
        public string Education { get; set; }
        public string Expertise { get; set; }
        public string Reason { get; set; }
        public string SourceTable { get; set; }
        public override IEnumerable<object> GetAtomicValues()
        {
            yield return  SourceId ;
            yield return  UniversityId ;
            yield return  UniversityName ;
            yield return  TeacherSourceId ;
            yield return  TeacherName ;
            yield return  Unit ;
            yield return  Rank ;
            yield return  Education ;
            yield return  Expertise ;
            yield return  Reason ;
            yield return SourceTable;
    }
    }
}
