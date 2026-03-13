using Infrastructure.Helper.PageParameter;
using Infrastructure.Helper.Validation.Interface;

namespace Infrastructure.Helper.Validation.Specifications
{
    public class AuditStatusAllowedSpecification : ISpecification<ParameterRequest>
    {
        public bool IsSatisfiedBy(ParameterRequest entity)
        {
            if (string.IsNullOrEmpty(entity.AuditStatus))
                return true;
            return entity.AuditStatus == "Y" || entity.AuditStatus == "N";
        }
    }
}
