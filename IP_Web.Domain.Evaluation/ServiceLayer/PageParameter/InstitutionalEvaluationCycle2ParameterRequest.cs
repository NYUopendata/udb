using Infrastructure.Helper.PageParameter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IP_Web.Domain.Evaluation.ServiceLayer.PageParameter
{
    public class InstitutionalEvaluationCycle2ParameterRequest : ParameterRequest
    {
        public string UniversityKey { get; set; }
    }
}