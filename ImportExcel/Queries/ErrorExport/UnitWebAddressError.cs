using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries.ErrorExport
{
    public class UnitWebAddressError : AbstractErrorItem<UnitWebAddressErrorViewModel>
    {
        public override string[] Headers => new string[] {"校庫學校唯一識別碼","學校代碼", "學校名稱", "校庫單位唯一識別碼", "單位名稱", "單位網址", "可存取","錯誤原因","來源資料表" };
    }

    public class UnitWebAddressErrorViewModel : ValueObject
    {
        public string SourceId { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string UnitId { get; set; }
        public string UnitName { get; set; }
        public string WebAddress { get; set; }
        public string IsAccess { get; set; }
        public string Reason { get; set; }
        public string SourceTable { get; set; }
        public override IEnumerable<object> GetAtomicValues()
        {
            yield return  SourceId ;
            yield return UniversityId;
            yield return  UniversityName ;
            yield return  UnitId ;
            yield return  UnitName ;
            yield return  WebAddress ;
            yield return  IsAccess ;
            yield return  Reason ;
            yield return  SourceTable ;
    }
    }
}
