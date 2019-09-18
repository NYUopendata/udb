using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Report.Interface
{
    public interface IStatCardAppService<TViewModel> : IReportTourCard<TViewModel>
    {
        CardModel GetTourCard(string Card, string Parameter);
    }
}