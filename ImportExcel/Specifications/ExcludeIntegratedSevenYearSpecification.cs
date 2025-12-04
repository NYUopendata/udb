using ImportExcel.OpenDataInputModel;
using System.Collections.Generic;
using System.Linq;

namespace ImportExcel.Specifications
{
    /// <summary>
    /// 過濾學2-1.畢業生數及其取得輔系、雙主修資格人數規則
    /// 規則：當 LEVEL='7' (七年一貫制) 時，過濾掉 STUDENT_STATUS 含有 "Graduate" 的學生
    /// 包含：Graduate (畢業生), MinorGraduate (畢業生取得輔系資格), DoubleMajorGraduate (畢業生取得雙主修資格)
    /// </summary>
    public class ExcludeIntegratedSevenYearSpecification
    {
        /// <summary>
        /// 過濾 STAT_STUDENT_STATISTICS 中的 DetialStudentList
        /// 當 LEVEL='7' 時，移除 STUDENT_STATUS 含有 "Graduate" 的學生
        /// </summary>
        /// <param name="entity">待過濾的學生統計資料</param>
        public void ApplyFilter(STAT_STUDENT_STATISTICS entity)
        {
            if (entity == null || entity.DetialStudentList == null)
                return;

            // 當 LEVEL = '7' 時，過濾掉 STUDENT_STATUS 含有 "Graduate" 的學生
            if (entity.LEVEL == "7")
            {
                entity.DetialStudentList = entity.DetialStudentList
                    .Where(student => student.STUDENT_STATUS == null || !student.STUDENT_STATUS.Contains("Graduate"))
                    .ToList();
            }
        }

        /// <summary>
        /// 檢查學生是否應該被過濾
        /// </summary>
        /// <param name="level">教育等級別</param>
        /// <param name="studentStatus">學生狀態</param>
        /// <returns>如果應該被過濾則返回 true</returns>
        public bool ShouldFilter(string level, string studentStatus)
        {
            return level == "7" && 
                   studentStatus != null && 
                   studentStatus.Contains("Graduate");
        }
    }
}
