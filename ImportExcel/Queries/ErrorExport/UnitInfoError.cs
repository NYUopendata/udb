using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries.ErrorExport
{
    public class UnitInfoError : AbstractErrorItem<UnitInfoErrorViewModel>
    {
        public override string[] Headers => new string[] { "校庫學校唯一識別碼", "學校代碼", "學校名稱", "校庫單位唯一識別碼", "單位名稱", "單位類型", "電話區碼", "電話號碼", "分機號碼", "傳真區碼", "傳真號碼", "電子郵件", "單位網址", "是否獨立聘任教師", "是否有獨立研究成效者","錯誤原因","來源資料表" };
    }

    public class UnitInfoErrorViewModel : ValueObject
    {
        public string SourceId { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string UnitSourceId { get; set; }
        public string UnitName { get; set; }
        public string UnitType { get; set; }
        public string AreaPhone { get; set; }
        public string Phone { get; set; }
        public string Extension { get; set; }
        public string AreaFax { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string WebAddress { get; set; }
        public string IndependentEngage { get; set; }
        public string IndependentResearch { get; set; }
        public string Reason { get; set; }
        public string SourceTable { get; set; }
        public override IEnumerable<object> GetAtomicValues()
        {
            yield return  SourceId ;
            yield return  UniversityId ;
            yield return  UniversityName ;
            yield return  UnitSourceId ;
            yield return  UnitName ;
            yield return  UnitType ;
            yield return  AreaPhone ;
            yield return  Phone ;
            yield return  Extension ;
            yield return  AreaFax ;
            yield return  Fax ;
            yield return Email;
            yield return  WebAddress ;
            yield return  IndependentEngage ;
            yield return  IndependentResearch ;
            yield return Reason;
            yield return SourceTable;
    }
    }
}
