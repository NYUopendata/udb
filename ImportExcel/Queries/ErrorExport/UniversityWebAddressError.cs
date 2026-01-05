using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries.ErrorExport
{
    public class UniversityWebAddressError : AbstractErrorItem<UniversityWebAddressErrorViewModel>
    {
        public override string[] Headers => new string[] { "校庫學校唯一識別碼", "學校代碼", "學校名稱", "學校網址", "可存取", "錯誤原因", "來源資料表" };
    }

    public class UniversityWebAddressErrorViewModel : ValueObject
    {
        public string SourceId { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string WebAddress { get; set; }
        public string IsAccess { get; set; }
        public string Reason { get; set; }
        public string SourceTable { get; set; }
        public override IEnumerable<object> GetAtomicValues()
        {
            yield return  SourceId;
            yield return  UniversityId;
            yield return  UniversityName;
            yield return  WebAddress;
            yield return  IsAccess;
            yield return  Reason;
            yield return  SourceTable;
        }
    }
}
