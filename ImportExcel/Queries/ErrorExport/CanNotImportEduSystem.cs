using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries.ErrorExport
{

    public class CanNotImportEduSystem : AbstractErrorItem<CanNotImportEduSystemViewModel>
    {
        public override string[] Headers => new string[] { "校庫學校唯一識別碼", "學校名稱", "校庫學院唯一識別碼", "學院名稱", "校庫學系唯一識別碼", "學系名稱", "學制班別","學制代碼", "學制名稱", "學位", "畢業學分", "一般修業年限", "最高修業年限", "學制狀態", "錯誤原因","來源資料表"};
    }

    public class CanNotImportEduSystemViewModel : ValueObject
    {
        public string SourceId { get; set; }
        public string UniversityName { get; set; }
        public string CollegeId { get; set; }
        public string CollegeName { get; set; }

        public string DepartmentId { get; set; }
        public string DepartmentName { get; set; }

        public string Class { get; set; }

        public string EduSystemId { get; set; }

        public string EduSystemName { get; set; }

        public string Level { get; set; }

        public string GraduateCredit { get; set; }

        public string RequireYear { get; set; }

        public string MaxRequireYear { get; set; }

        public string Status { get; set; }

        public string Reason { get; set; }

        public string SourceTable { get; set; }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return SourceId;
            yield return UniversityName;
            yield return CollegeId;
            yield return CollegeName;
            yield return DepartmentId;
            yield return DepartmentName;
            yield return Class;
            yield return EduSystemId;
            yield return EduSystemName;
            yield return Level;
            yield return GraduateCredit;
            yield return RequireYear;
            yield return MaxRequireYear;
            yield return Status;
            yield return Reason;
            yield return SourceTable;
        }
    }
}
