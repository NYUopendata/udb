using IP_Web.Domain.Specifications;
using ImportExcel.OpenDataInputModel;
using System.Linq;

namespace ImportExcel.Specifications
{
    /// <summary>
    /// 規格：過濾學2-1.畢業生數及其取得輔系、雙主修資格人數規則
    /// 規則：
    /// - 當 STUDENT_STATUS 含有 "Graduate" 時，若 LEVEL='7' 應被過濾
    /// </summary>
    public class ExcludeIntegratedSevenYearSpecification : ISpecification<STAT_STUDENT_STATISTICS>
    {
        public bool IsSatisfiedBy(STAT_STUDENT_STATISTICS entity)
        {
            if (entity == null || string.IsNullOrEmpty(entity.LEVEL))
                return true;

            // 當 LEVEL 不是 '7' 時，保留所有學生
            if (entity.LEVEL != "7")
                return true;

            // 當 LEVEL = '7' 時，過濾掉 STUDENT_STATUS 含有 "Graduate" 的學生
            if (entity.DetialStudentList != null && entity.DetialStudentList.Any())
            {
                entity.DetialStudentList = entity.DetialStudentList
                    .Where(student => student.STUDENT_STATUS == null || !student.STUDENT_STATUS.Contains("Graduate"))
                    .ToList();
            }

            // 如果過濾後還有學生，則保留此記錄
            return entity.DetialStudentList == null || entity.DetialStudentList.Any();
        }
    }
}
