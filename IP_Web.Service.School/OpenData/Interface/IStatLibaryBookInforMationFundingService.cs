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
    public interface IStatLibaryBookInforMationFundingService : IFilterBaseService<StatLibaryBookInforMationFundingViewModel, OPENDATA_STAT_U_LIBARY_BOOK_INFORMATION_FUNDING_REPORT_VIEW, IStatLibaryBookInforMationFunding>
    {
    }
}
