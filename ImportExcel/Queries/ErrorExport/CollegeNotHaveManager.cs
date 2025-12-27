using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries.ErrorExport
{
    public class CollegeNotHaveManager : AbstractErrorItem<CollegeNotHaveManagerViewModel>
    {
        public override string[] Headers => new string[] { "校庫學校唯一識別碼", "學校統計處代碼", "學校名稱", "校庫學院唯一識別碼", "學院名稱", "錯誤原因","來源資料表"};
    }

    public class CollegeNotHaveManagerViewModel : ValueObject
    {
        public string SourceId { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }
        public string CollegeId { get; set; }
        public string CollegeName { get; set; }
        public string Reason { get; set; }
        public string SourceTable { get; set; }
        public override IEnumerable<object> GetAtomicValues()
        {
            yield return  SourceId;
            yield return  UniversityId;
            yield return  UniversityName;
            yield return  CollegeId;
            yield return  CollegeName;
            yield return  Reason;
            yield return SourceTable;
    }
    }
}
