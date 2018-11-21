using IP_Web.DataAccess.Heip;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Service.School.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.School.OpenData.Interface
{
    public interface ISirdSchoolFeesChargesStandardsService : IFilterBaseService<SirdSchoolFeesChargesStandardsViewModel, OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW, ISirdSchoolFeesChargesStandards>
    {
    }
}
