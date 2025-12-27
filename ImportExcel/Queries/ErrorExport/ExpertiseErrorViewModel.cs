using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries.ErrorExport
{
    public class ExpertiseErrorList: AbstractErrorItem<ExpertiseErrorViewModel>
    {
        public override string[] Headers =>new string[] { "學年度", "校庫學校唯一識別碼", "學校代碼", "學校名稱", "單位名稱", "校庫教師唯一識別碼", "教師姓名", "學術專長", "錯誤欄位", "錯誤原因代碼", "錯誤原因名稱", "備註", "檢核人員", "檢核時間","來源資料表" };
    }

    public class ExpertiseErrorViewModel : ValueObject
    {
        public string Year { get; set; }
        public string SourceId { get; set; }

        public string UniversityId { get; set; }

        public string  UniversityName { get; set; }
        public string  Unit { get; set; }

        public string TeacherKey { get; set; }

        public string TeacherName { get; set; }

        public string Expertise { get; set; }

        public string ErrorColumn { get; set; }

        public string ErrorCode { get; set; }

        public string Reason { get; set; }

        public string Comment { get; set; }

        public string VerifyBy { get; set; }

        public string VerifiedDate { get; set; }

        public string SourceTable { get; set; }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Year;
            yield return SourceId;
            yield return UniversityId;
            yield return UniversityName;
            yield return Unit;
            yield return TeacherKey;
            yield return TeacherName;
            yield return Expertise;
            yield return ErrorColumn;
            yield return ErrorCode;
            yield return Reason;
            yield return Comment;
            yield return VerifyBy;
            yield return VerifiedDate;
            yield return SourceTable;
        }
    }
}
