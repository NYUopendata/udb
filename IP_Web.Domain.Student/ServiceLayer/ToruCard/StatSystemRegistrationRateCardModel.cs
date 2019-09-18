using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Entities.StatCard.Interface;
using IP_Web.Domain.Helper.ToruCard;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class StatSystemRegistrationRateCardModel : CardModel
    {
        public StatSystemRegistrationRateCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"";
        }
    }
}