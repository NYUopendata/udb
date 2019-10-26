using Infrastructure.Helper.PageParameter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IP_Web.Domain.Finance.ServiceLayer.PageParameter
{
    public class AccountingPrivateBalanceOfPaymentsParameterRequest : ParameterRequest
    {
        public string[] Year { get; set; }
        public string[] ComputationYear { get; set; }
        public string[] BuildType { get; set; }
        public string[] UniversityType { get; set; }
        public string[] UniversityList { get; set; }

        public string UniversityKey { get; set; }
    }
}