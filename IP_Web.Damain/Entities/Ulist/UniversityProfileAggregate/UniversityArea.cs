using IP_Web.Damain.Entities.Ulist.UniversityAggregate.Validations;
using IP_Web.Damain.Helper.Validation;
using IP_Web.Damain.Helper.Validation.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Entities.Ulist
{
    /// <summary>
    /// ValueObject
    /// </summary>
    public class UniversityArea : ISelfValidation
    {
        public string StatUniverstityID { get; set; }

        public string AreaName { get; set; }

        public string AreaType { get; set; }

        public string CountyID { get; set; }

        public string AddressNumber { get; set; }

        public string Address { get; set; }

        public string PlaceOfDelivery { get; set; }

        public string AreaPhoneNumber { get; set; }

        public string Phone { get; set; }

        public string PhoneExtension { get; set; }

        public string AreaFaxNumber { get; set; }

        public string Fax { get; set; }

        public ValidationResult ValidationResult { get; private set; }

        public bool IsValid
        {
            get
            {
                var fiscal = new UniversityAreaValidValidation();
                ValidationResult = fiscal.Valid(this);
                return ValidationResult.IsValid;
            }
        }
    }
}