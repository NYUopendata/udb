using IP_Web.Domain.Specifications;
using ImportExcel.OpenDataInputModel;
using System.Linq;

namespace ImportExcel.Specifications
{
    /// <summary>
    /// 規格：排除不符合的畢業學分結構資料列。
    /// 規則：
    /// - 當 `DEPARTMENT_NAME` 含有「中心」時排除。
    /// - 當 `DEPARTMENT_NAME` 含有「不分」時排除。
    /// - 當任一 `SubjectType` 之 `CLASS` = "Total" 且 `CREDITS` = 0 時排除。
    /// </summary>
    public class NoCenterSpecification : ISpecification<CreateGraduateCreditStructureCommand>
    {
        public bool IsSatisfiedBy(CreateGraduateCreditStructureCommand entity)
        {
            var name = entity?.DEPARTMENT_NAME ?? string.Empty;

            // 過濾系所名稱包含「中心」
            if (ContainsCenter(entity.DEPARTMENT_NAME))
                return false;

            // 過濾系所名稱包含「不分」且 總學分為 0 時過濾
            if (ContainsUndivided(entity.DEPARTMENT_NAME) && HasZeroTotalCredits(entity))
                return false;
            return true;
        }

        private bool ContainsCenter(string name)
        {
            return name.IndexOf("中心", System.StringComparison.Ordinal) >= 0;
        }

        private bool ContainsUndivided(string name)
        {
            return name.IndexOf("不分", System.StringComparison.Ordinal) >= 0;
        }

        private bool HasZeroTotalCredits(CreateGraduateCreditStructureCommand entity)
        {
            return entity?.SubjectTypeList != null &&
                   entity.SubjectTypeList.Any(s => s.CLASS == "Total" && s.CREDITS == 0);
        }
    }
}
