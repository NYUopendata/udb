using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.ToruCard
{
    public class SirdUniversityActualTeachingMoreThanBasicTeachHoursCardModel : StatCardModel
    {
        public SirdUniversityActualTeachingMoreThanBasicTeachHoursCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @"";
        }
    }
}