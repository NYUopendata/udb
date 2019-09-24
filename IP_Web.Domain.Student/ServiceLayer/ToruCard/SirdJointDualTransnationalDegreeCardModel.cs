using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.ToruCard
{
    public class SirdJointDualTransnationalDegreeCardModel : StatCardModel
    {
        public SirdJointDualTransnationalDegreeCardModel(IEnumerable<IOpenDataSampleData> origenalSampleSource, string objectId) : base(origenalSampleSource, objectId)
        {
            Definition = @" ";
        }

        ///// <summary>
        ///// 年度
        ///// </summary>
        //public int Year;

        //public int Total;
    }
}