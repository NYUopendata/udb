using IP_Web.Domain.Specifications;
using ImportExcel.Queries;
using System;

namespace ImportExcel.Specifications
{
    /// <summary>
    /// 規格：排除非現行學校的資料。
    /// 規則：
    /// - 使用 IUniversityQueryService.Find 檢查學校的 State 是否為 "CURRENT"
    /// - 若學校不是現行狀態(State != "CURRENT")，則 return false 表示不符合規格
    /// </summary>
    /// <typeparam name="T">實體類型</typeparam>
    public class InactiveSchoolSpecification<T> : ISpecification<T> where T : class
    {
        private readonly IUniversityQueryService _universityQueryService;
        private readonly Func<T, string> _universityIdSelector;

        public InactiveSchoolSpecification(
            IUniversityQueryService universityQueryService, 
            Func<T, string> universityIdSelector)
        {
            _universityQueryService = universityQueryService;
            _universityIdSelector = universityIdSelector;
        }

        public bool IsSatisfiedBy(T entity)
        {
            if (entity == null)
                return false;

            var universityId = _universityIdSelector(entity);
            if (string.IsNullOrEmpty(universityId))
                return false;

            var isCurrentUniversity = _universityQueryService.Find(universityId);
            
            return isCurrentUniversity != null;
        }
    }
}
