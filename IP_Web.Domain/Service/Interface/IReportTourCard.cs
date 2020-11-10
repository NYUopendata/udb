using IP_Web.Domain.Entities.StatCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Service.Interface
{
    public interface IReportTourCard<TViewModel>
    {
        //CardModel GetTourCard(string Card, string Parameter);

        StatCardModel BuildSampleData(IEnumerable<TViewModel> source, string objectId);

        //CardModel SetCardModel(OpenDataStatCard statCard);
    }
}