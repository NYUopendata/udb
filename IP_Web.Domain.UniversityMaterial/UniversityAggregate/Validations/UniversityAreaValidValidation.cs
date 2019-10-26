using IP_Web.Domain.UniversityMaterial.UniversityAggregate.Specifications;
using IP_Web.Domain.UniversityMaterial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Helper.Validation;

namespace IP_Web.Domain.Entities.Ulist.UniversityAggregate.Validations
{
    public class UniversityAreaValidValidation : Validation<UniversityAddress>
    {
        public UniversityAreaValidValidation()
        {
            base.AddRule(new ValidationRule<UniversityAddress>(new UniversityAreaAreaNameMustBeLowerThan80Spec(), "123"));
        }
    }
}