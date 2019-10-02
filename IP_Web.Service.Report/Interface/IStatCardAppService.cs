using IP_Web.Domain.Entities.StatCard;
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
        StatCardModel GetTourCard(string Card, string Parameter);

        //string CombineFilterParameterByJson();
    }
}