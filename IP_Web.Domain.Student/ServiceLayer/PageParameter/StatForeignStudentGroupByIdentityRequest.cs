using Infrastructure.Helper.PageParameter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IP_Web.Domain.Student.ServiceLayer.PageParameter
{
    public class StatForeignStudentGroupByIdentityParameterRequest : OpenDataParameterRequest
    {
        public string[] AreaNation { get; set; }
    }
}