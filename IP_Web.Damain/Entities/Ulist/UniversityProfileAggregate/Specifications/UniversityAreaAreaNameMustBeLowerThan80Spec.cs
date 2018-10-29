using IP_Web.Damain.Entities.Ulist;
using IP_Web.Damain.Helper.Validation.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Entities.Ulist.UniversityAggregate.Specifications
{
    public class UniversityAreaAreaNameMustBeLowerThan80Spec : ISpecification<UniversityArea>
    {
        public bool IsSatisfiedBy(UniversityArea entity)
        {
            return entity.AreaName.Trim().Length < 80;
        }
    }
}