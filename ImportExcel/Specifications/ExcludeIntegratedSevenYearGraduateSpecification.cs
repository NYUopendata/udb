using IP_Web.Domain.Specifications;
using ImportExcel.OpenDataInputModel;
using System.Linq;

namespace ImportExcel.Specifications
{
    /// <summary>
    /// 規格：排除七年一貫學制的畢業生統計資料。
    /// 規則：
    /// - 當 `LEVEL` = '7' (七年一貫學制) 且 `DetialStudentList` 中任一項目的 `STUDENT_STATUS` 為 "MinorGraduate" 或 "DoubleMajorGraduate" 時，
    ///   return false 表示此筆資料不符合規格，應被過濾。
    /// </summary>
    public class ExcludeIntegratedSevenYearGraduateSpecification : ISpecification<STAT_STUDENT_STATISTICS>
    {
        public bool IsSatisfiedBy(STAT_STUDENT_STATISTICS entity)
        {
            if (entity == null || entity.DetialStudentList == null)
                return true;

            // 如果不是七年一貫學制，則通過規格
            if (entity.LEVEL != "7")
                return true;

            // 當 LEVEL = '7' 時，檢查 DetialStudentList 中是否有 MinorGraduate 或 DoubleMajorGraduate
            // 如果有，return false 表示此筆資料應被過濾
            bool hasGraduateStatus = entity.DetialStudentList
                .Any(student => IsGraduateStatus(student.STUDENT_STATUS));

            return !hasGraduateStatus;
        }
        
        private bool IsGraduateStatus(string studentStatus)
            => studentStatus == "MinorGraduate" || studentStatus == "DoubleMajorGraduate";
    }
}
